using System.Net;
using System.Security.Claims;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nexo.Testing;
using Nexo.Web.Data;
using Nexo.Web.Domain;
using Nexo.Web.Services;

namespace Nexo.Web.Tests;

[Trait("Category", "Integration")]
public sealed class CatalogTests : IAsyncLifetime
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "nexo-catalog-test-" + Guid.NewGuid().ToString("N"));
    private NexoFactory factory = null!;
    public Task InitializeAsync() { factory = new NexoFactory(directory); _ = factory.Services; return Task.CompletedTask; }
    public async Task DisposeAsync()
    {
        await factory.DisposeAsync(); SqliteConnection.ClearAllPools();
        Assert.StartsWith(Path.GetFullPath(Path.GetTempPath()), Path.GetFullPath(directory), StringComparison.OrdinalIgnoreCase);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
    }
    private async Task<T> Read<T>(Func<ApplicationDbContext, Task<T>> action)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }
    private async Task<HttpClient> Admin()
    {
        var client = factory.Browser(); await NexoFactory.LoginAsync(client, "ana", "Nexo.Ana2026!"); return client;
    }
    private static async Task<HttpResponseMessage> Post(HttpClient client, string path, Dictionary<string,string> data)
    {
        data["__RequestVerificationToken"] = await NexoFactory.TokenAsync(client, "/Perfil");
        return await client.PostAsync(path, new FormUrlEncodedContent(data));
    }
    private static Dictionary<string,string> EmployeeFields(long org, string code = "NUEVO") => new()
    {
        ["Input.OrganizationId"] = org.ToString(), ["Input.Code"] = code, ["Input.DisplayName"] = "Persona de prueba", ["Input.Email"] = "prueba@nexo.local"
    };
    private static ClaimsPrincipal Actor(string role) => new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "test"), new Claim(ClaimTypes.Role, role)], "Test"));
    private async Task Reset(DemoScenario scenario)
    {
        await using var scope = factory.Services.CreateAsyncScope(); var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var marker = (await db.Parameters.SingleAsync()).DemoInitializedUtc.Ticks;
        var result = await scope.ServiceProvider.GetRequiredService<DemoResetService>().ResetAsync(Actor(DemoAccounts.AdministratorRole), scenario, new DateOnly(2026,12,15), "RESTABLECER", marker);
        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData("/Administracion/Organizaciones")]
    [InlineData("/Administracion/Organizaciones/Editar")]
    [InlineData("/Administracion/Organizaciones/Detalle/1")]
    [InlineData("/Administracion/Empleados")]
    [InlineData("/Administracion/Empleados/Editar")]
    [InlineData("/Administracion/Empleados/Detalle/1")]
    [InlineData("/Administracion/Demostracion")]
    public async Task Catalog_reads_require_an_administrator(string path)
    {
        using var anonymous = factory.Browser();
        Assert.Contains("/Acceso/Entrar", (await anonymous.GetAsync(path)).Headers.Location!.ToString());
        using var employee = factory.Browser(); await NexoFactory.LoginAsync(employee);
        var result = await employee.GetAsync(path);
        Assert.Equal(HttpStatusCode.Redirect, result.StatusCode);
        Assert.Contains("/Acceso/Denegado", result.Headers.Location!.ToString());
        Assert.DoesNotContain("EMP001", await result.Content.ReadAsStringAsync());
        using var admin = await Admin(); Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync(path)).StatusCode);
    }

    [Theory]
    [InlineData("/Administracion/Organizaciones/Editar")]
    [InlineData("/Administracion/Organizaciones/Editar/1")]
    [InlineData("/Administracion/Organizaciones/Detalle/1?handler=Baja")]
    [InlineData("/Administracion/Empleados/Editar")]
    [InlineData("/Administracion/Empleados/Editar/1")]
    [InlineData("/Administracion/Empleados/Detalle/1?handler=Baja")]
    [InlineData("/Administracion/Demostracion")]
    public async Task Employee_writes_with_a_valid_antiforgery_token_are_denied(string path)
    {
        using var client = factory.Browser(); await NexoFactory.LoginAsync(client);
        var before = await Read(async db => new { Org = (await db.Organizations.SingleAsync()).Name, Employees = await db.Employees.CountAsync(), Requests = await db.ReservationRequests.CountAsync() });
        var response = await Post(client,path,new() { ["Input.Name"]="No autorizado", ["Revision"]="1", ["Input.Confirmation"]="RESTABLECER" });
        Assert.Equal(HttpStatusCode.Redirect,response.StatusCode); Assert.Contains("/Acceso/Denegado",response.Headers.Location!.ToString());
        Assert.Equal(before,await Read(async db => new { Org = (await db.Organizations.SingleAsync()).Name, Employees = await db.Employees.CountAsync(), Requests = await db.ReservationRequests.CountAsync() }));
    }

    [Fact]
    public async Task Services_also_deny_an_employee_before_touching_data()
    {
        await using var scope = factory.Services.CreateAsyncScope(); var service = scope.ServiceProvider.GetRequiredService<CatalogService>();
        var actor = Actor(DemoAccounts.EmployeeRole);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>service.SaveOrganizationAsync(actor,null,new()));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>service.DeactivateOrganizationAsync(actor,1,1));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>service.SaveEmployeeAsync(actor,null,new()));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>service.DeactivateEmployeeAsync(actor,1,1));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(()=>scope.ServiceProvider.GetRequiredService<DemoResetService>().ResetAsync(actor,DemoScenario.Complete,new DateOnly(2026,12,2),"RESTABLECER",0));
    }

    [Fact]
    public async Task Mutations_without_antiforgery_cannot_write()
    {
        using var client = await Admin(); var org = await Read(db=>db.Organizations.AsNoTracking().SingleAsync());
        var response = await client.PostAsync("/Administracion/Organizaciones/Editar/"+org.Id,new FormUrlEncodedContent(new Dictionary<string,string>{{"Input.Name","No debe guardarse"},{"Input.Revision",org.Revision.ToString()}}));
        Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode); Assert.Equal(org.Name,await Read(db=>db.Organizations.Select(x=>x.Name).SingleAsync()));
    }

    [Fact]
    public async Task An_existing_active_organization_blocks_a_second_one()
    {
        using var client = await Admin(); var response = await Post(client,"/Administracion/Organizaciones/Editar",new(){["Input.Name"]="Segunda"});
        Assert.Equal(HttpStatusCode.OK,response.StatusCode); Assert.Contains("Ya existe una organización activa",WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
        Assert.Equal(1,await Read(db=>db.Organizations.CountAsync()));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task Missing_names_do_not_replace_existing_organization(string? name)
    {
        using var client = await Admin(); var org = await Read(db=>db.Organizations.AsNoTracking().SingleAsync());
        var fields = new Dictionary<string,string>{["Input.Revision"]=org.Revision.ToString()}; if(name is not null)fields["Input.Name"]=name;
        var response=await Post(client,"/Administracion/Organizaciones/Editar/"+org.Id,fields);
        Assert.Equal(HttpStatusCode.OK,response.StatusCode); Assert.Equal(org.Name,await Read(db=>db.Organizations.Select(x=>x.Name).SingleAsync()));
    }

    [Fact]
    public async Task An_old_organization_form_cannot_overwrite_a_newer_change()
    {
        using var client=await Admin();var org=await Read(db=>db.Organizations.AsNoTracking().SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await Post(client,"/Administracion/Organizaciones/Editar/"+org.Id,new(){["Input.Name"]="Nombre vigente",["Input.Revision"]=org.Revision.ToString()})).StatusCode);
        var response=await Post(client,"/Administracion/Organizaciones/Editar/"+org.Id,new(){["Input.Name"]="Cambio antiguo",["Input.Revision"]=org.Revision.ToString()});
        Assert.Equal(HttpStatusCode.Conflict,response.StatusCode);Assert.Equal("Nombre vigente",await Read(db=>db.Organizations.Select(x=>x.Name).SingleAsync()));
    }

    [Theory]
    [InlineData("site")]
    [InlineData("employee")]
    [InlineData("team")]
    [InlineData("department")]
    public async Task Every_active_organizational_relation_blocks_deactivation(string kind)
    {
        await Reset(DemoScenario.OrganizationOnly);var org=await Read(db=>db.Organizations.AsNoTracking().SingleAsync());
        await Read(async db=>{object relation=kind switch {"site"=>new Site{OrganizationId=org.Id,Code="S",Name="Sede"},"employee"=>new Employee{OrganizationId=org.Id,Code="E",DisplayName="Persona",Email="p@nexo.local"},"team"=>new Team{OrganizationId=org.Id,Code="T",Name="Equipo"},_=>new Department{OrganizationId=org.Id,Code="D",Name="Departamento"}};db.Add(relation);await db.SaveChangesAsync();return true;});
        using var client=await Admin();var result=await Post(client,"/Administracion/Organizaciones/Detalle/"+org.Id+"?handler=Baja",new(){["Revision"]=org.Revision.ToString()});
        Assert.Equal(HttpStatusCode.OK,result.StatusCode);Assert.Contains("No se puede dar de baja",WebUtility.HtmlDecode(await result.Content.ReadAsStringAsync()));Assert.True(await Read(db=>db.Organizations.Select(x=>x.IsActive).SingleAsync()));
    }

    [Fact]
    public async Task An_isolated_organization_can_be_deactivated_and_a_new_one_created()
    {
        await Reset(DemoScenario.OrganizationOnly);using var client=await Admin();var org=await Read(db=>db.Organizations.AsNoTracking().SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await Post(client,"/Administracion/Organizaciones/Detalle/"+org.Id+"?handler=Baja",new(){["Revision"]=org.Revision.ToString()})).StatusCode);
        var response=await Post(client,"/Administracion/Organizaciones/Editar",new(){["Input.Name"]="Nueva organización"});Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);
        Assert.Equal(2,await Read(db=>db.Organizations.CountAsync()));Assert.False(await Read(db=>db.Organizations.Where(x=>x.Id==org.Id).Select(x=>x.IsActive).SingleAsync()));
        Assert.Equal("Nueva organización",await Read(db=>db.Organizations.Where(x=>x.IsActive).Select(x=>x.Name).SingleAsync()));
    }

    [Fact]
    public async Task Creating_an_employee_ignores_account_and_role_overposting()
    {
        using var client=await Admin();var org=await Read(db=>db.Organizations.Select(x=>x.Id).SingleAsync());
        var fields=EmployeeFields(org,"nuevo");fields["Input.UserAccountId"]="inventada";fields["Input.Role"]="Administrador";fields["Input.IsActive"]="false";
        var response=await Post(client,"/Administracion/Empleados/Editar",fields);Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);
        var employee=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Code=="NUEVO"));Assert.Null(employee.UserAccountId);Assert.True(employee.IsActive);Assert.Equal(2,await Read(db=>db.Users.CountAsync()));
        Assert.Contains("Sin cuenta vinculada",WebUtility.HtmlDecode(await client.GetStringAsync(response.Headers.Location)));
    }

    [Theory]
    [InlineData("Input.Code", "")]
    [InlineData("Input.Code", "código!")]
    [InlineData("Input.DisplayName", "")]
    [InlineData("Input.Email", "sin-correo")]
    [InlineData("Input.OrganizationId", "99999")]
    [InlineData("Input.DepartmentId", "99999")]
    public async Task Invalid_employee_fields_do_not_insert_a_row(string field,string value)
    {
        using var client=await Admin();var fields=EmployeeFields(await Read(db=>db.Organizations.Select(x=>x.Id).SingleAsync()));fields[field]=value;
        var response=await Post(client,"/Administracion/Empleados/Editar",fields);Assert.Equal(HttpStatusCode.OK,response.StatusCode);Assert.Equal(19,await Read(db=>db.Employees.CountAsync()));
        Assert.NotEmpty(NexoFactory.ValidationErrors(await response.Content.ReadAsStringAsync()));
    }

    [Fact]
    public async Task Inactive_or_foreign_departments_cannot_be_assigned()
    {
        using var client=await Admin();var org=await Read(db=>db.Organizations.Select(x=>x.Id).SingleAsync());
        var department=await Read(async db=>{var other=new Organization{Name="Histórica",IsActive=false};db.Add(other);await db.SaveChangesAsync();var item=new Department{OrganizationId=other.Id,Code="D",Name="Ajeno"};db.Add(item);await db.SaveChangesAsync();return item;});
        var fields=EmployeeFields(org);fields["Input.DepartmentId"]=department.Id.ToString();Assert.Equal(HttpStatusCode.OK,(await Post(client,"/Administracion/Empleados/Editar",fields)).StatusCode);
        await Read(async db=>{var own=await db.Departments.SingleAsync(x=>x.OrganizationId==org);own.IsActive=false;await db.SaveChangesAsync();return true;});
        fields["Input.DepartmentId"]=(await Read(db=>db.Departments.Where(x=>x.OrganizationId==org).Select(x=>x.Id).SingleAsync())).ToString();Assert.Equal(HttpStatusCode.OK,(await Post(client,"/Administracion/Empleados/Editar",fields)).StatusCode);
        Assert.Equal(19,await Read(db=>db.Employees.CountAsync()));
    }

    [Fact]
    public async Task Concurrent_duplicate_creates_produce_one_employee()
    {
        using var first=await Admin();using var second=await Admin();var org=await Read(db=>db.Organizations.Select(x=>x.Id).SingleAsync());
        var results=await Task.WhenAll(Post(first,"/Administracion/Empleados/Editar",EmployeeFields(org,"nuevo")),Post(second,"/Administracion/Empleados/Editar",EmployeeFields(org,"NUEVO")));
        Assert.Single(results,x=>x.StatusCode==HttpStatusCode.Redirect);Assert.All(results,x=>Assert.Contains(x.StatusCode,new[]{HttpStatusCode.Redirect,HttpStatusCode.OK,HttpStatusCode.Conflict}));
        Assert.Equal(1,await Read(db=>db.Employees.CountAsync(x=>x.Code=="NUEVO")));
    }

    [Theory]
    [InlineData("EMP001")]
    [InlineData("EMP003")]
    [InlineData("EMP017")]
    [InlineData("EMP018")]
    public async Task Active_requests_block_employee_deactivation_including_an_unprocessed_expiration(string code)
    {
        using var client=await Admin();var employee=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Code==code));
        var result=await Post(client,"/Administracion/Empleados/Detalle/"+employee.Id+"?handler=Baja",new(){["Revision"]=employee.Revision.ToString()});Assert.Equal(HttpStatusCode.OK,result.StatusCode);Assert.True(await Read(db=>db.Employees.Where(x=>x.Id==employee.Id).Select(x=>x.IsActive).SingleAsync()));
    }

    [Fact]
    public async Task A_logical_deletion_preserves_inactive_history_and_reserves_the_code()
    {
        using var client=await Admin();var employee=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Code=="EMP019"));
        await Read(async db=>{db.ReservationRequests.Add(new(){EmployeeId=employee.Id,ZoneId=await db.Zones.OrderBy(x=>x.Id).Select(x=>x.Id).FirstAsync(),Day=new DateOnly(2026,12,1),Status=RequestStatus.Cancelled,CreatedUtc=DateTime.UtcNow});await db.SaveChangesAsync();return true;});
        Assert.Equal(HttpStatusCode.Redirect,(await Post(client,"/Administracion/Empleados/Detalle/"+employee.Id+"?handler=Baja",new(){["Revision"]=employee.Revision.ToString()})).StatusCode);
        Assert.False(await Read(db=>db.Employees.Where(x=>x.Id==employee.Id).Select(x=>x.IsActive).SingleAsync()));Assert.Equal(1,await Read(db=>db.ReservationRequests.CountAsync(x=>x.EmployeeId==employee.Id)));
        Assert.Equal(HttpStatusCode.OK,(await Post(client,"/Administracion/Empleados/Editar",EmployeeFields(employee.OrganizationId,"emp019"))).StatusCode);Assert.Equal(19,await Read(db=>db.Employees.CountAsync()));
    }

    [Fact]
    public async Task Old_employee_forms_and_invalid_identifiers_cannot_overwrite_data()
    {
        using var client=await Admin();var employee=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Code=="EMP019"));var fields=EmployeeFields(employee.OrganizationId,employee.Code);fields["Input.Revision"]=employee.Revision.ToString();fields["Input.DisplayName"]="Nombre vigente";
        Assert.Equal(HttpStatusCode.Redirect,(await Post(client,"/Administracion/Empleados/Editar/"+employee.Id,fields)).StatusCode);
        fields["Input.DisplayName"]="Formulario antiguo";Assert.Equal(HttpStatusCode.Conflict,(await Post(client,"/Administracion/Empleados/Editar/"+employee.Id,fields)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await Post(client,"/Administracion/Empleados/Editar/99999",fields)).StatusCode);Assert.Equal("Nombre vigente",await Read(db=>db.Employees.Where(x=>x.Id==employee.Id).Select(x=>x.DisplayName).SingleAsync()));
    }

    [Fact]
    public async Task Explicit_reset_requires_confirmation_preserves_accounts_and_rejects_an_old_reset_form()
    {
        using var client=await Admin();var accounts=await Read(db=>db.Users.AsNoTracking().OrderBy(x=>x.Id).Select(x=>new{x.Id,x.PasswordHash}).ToArrayAsync());var marker=await Read(db=>db.Parameters.AsNoTracking().SingleAsync());
        var fields=new Dictionary<string,string>{["Input.Scenario"]="1",["Input.ReferenceDay"]="2026-12-15",["Input.Initialization"]=marker.DemoInitializedUtc.Ticks.ToString(),["Input.Confirmation"]="no"};
        Assert.Equal(HttpStatusCode.OK,(await Post(client,"/Administracion/Demostracion",fields)).StatusCode);Assert.Equal(marker.DemoInitializedUtc,await Read(db=>db.Parameters.Select(x=>x.DemoInitializedUtc).SingleAsync()));
        fields["Input.Confirmation"]="RESTABLECER";Assert.Equal(HttpStatusCode.Redirect,(await Post(client,"/Administracion/Demostracion",fields)).StatusCode);
        Assert.Equal(new DateOnly(2026,12,15),await Read(db=>db.Parameters.Select(x=>x.DemoReferenceDate).SingleAsync()));Assert.Equal(20,await Read(db=>db.ReservationRequests.CountAsync()));Assert.Equal(accounts,await Read(db=>db.Users.AsNoTracking().OrderBy(x=>x.Id).Select(x=>new{x.Id,x.PasswordHash}).ToArrayAsync()));
        Assert.Equal(HttpStatusCode.Conflict,(await Post(client,"/Administracion/Demostracion",fields)).StatusCode);
    }

    [Fact]
    public async Task Team_membership_alone_blocks_a_deactivation_and_inactive_organizations_block_hiring()
    {
        using var client=await Admin();var employee=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Code=="EMP019"));
        await Read(async db=>{db.TeamMemberships.Add(new(){TeamId=await db.Teams.Select(x=>x.Id).SingleAsync(),EmployeeId=employee.Id});await db.SaveChangesAsync();return true;});
        Assert.Equal(HttpStatusCode.OK,(await Post(client,"/Administracion/Empleados/Detalle/"+employee.Id+"?handler=Baja",new(){["Revision"]=employee.Revision.ToString()})).StatusCode);
        Assert.True(await Read(db=>db.Employees.Where(x=>x.Id==employee.Id).Select(x=>x.IsActive).SingleAsync()));
        var historical=await Read(async db=>{var item=new Organization{Name="Histórica",IsActive=false};db.Add(item);await db.SaveChangesAsync();return item.Id;});
        Assert.Equal(HttpStatusCode.OK,(await Post(client,"/Administracion/Empleados/Editar",EmployeeFields(historical))).StatusCode);Assert.Equal(19,await Read(db=>db.Employees.CountAsync()));
    }

    [Fact]
    public async Task Editing_cannot_borrow_a_code_or_transfer_an_employee_to_another_organization()
    {
        using var client=await Admin();var employee=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Code=="EMP019"));
        var fields=EmployeeFields(employee.OrganizationId,"EMP001");fields["Input.Revision"]=employee.Revision.ToString();
        Assert.Equal(HttpStatusCode.OK,(await Post(client,"/Administracion/Empleados/Editar/"+employee.Id,fields)).StatusCode);
        fields["Input.Code"]=employee.Code;fields["Input.OrganizationId"]="99999";
        Assert.Equal(HttpStatusCode.OK,(await Post(client,"/Administracion/Empleados/Editar/"+employee.Id,fields)).StatusCode);
        var stored=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Id==employee.Id));Assert.Equal(employee.Code,stored.Code);Assert.Equal(employee.OrganizationId,stored.OrganizationId);Assert.Equal(employee.Revision,stored.Revision);
    }

    [Fact]
    public async Task A_newer_edit_prevents_deactivation_from_an_old_form_and_names_are_html_encoded()
    {
        using var client=await Admin();var employee=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Code=="EMP019"));
        var fields=EmployeeFields(employee.OrganizationId,employee.Code);fields["Input.Revision"]=employee.Revision.ToString();fields["Input.DisplayName"]="<script>alert(1)</script>";
        Assert.Equal(HttpStatusCode.Redirect,(await Post(client,"/Administracion/Empleados/Editar/"+employee.Id,fields)).StatusCode);
        var html=await client.GetStringAsync("/Administracion/Empleados/Detalle/"+employee.Id);Assert.DoesNotContain("<script>alert(1)</script>",html);Assert.Contains("&lt;script&gt;",html);
        Assert.Equal(HttpStatusCode.Conflict,(await Post(client,"/Administracion/Empleados/Detalle/"+employee.Id+"?handler=Baja",new(){["Revision"]=employee.Revision.ToString()})).StatusCode);Assert.True(await Read(db=>db.Employees.Where(x=>x.Id==employee.Id).Select(x=>x.IsActive).SingleAsync()));
    }

    [Fact]
    public async Task Http_catalog_changes_and_deletions_survive_a_real_host_restart()
    {
        var org=await Read(db=>db.Organizations.AsNoTracking().SingleAsync());var employee=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Code=="EMP019"));
        using(var client=await Admin())
        {
            Assert.Equal(HttpStatusCode.Redirect,(await Post(client,"/Administracion/Organizaciones/Editar/"+org.Id,new(){["Input.Name"]="Oficina persistida",["Input.Revision"]=org.Revision.ToString()})).StatusCode);
            Assert.Equal(HttpStatusCode.Redirect,(await Post(client,"/Administracion/Empleados/Detalle/"+employee.Id+"?handler=Baja",new(){["Revision"]=employee.Revision.ToString()})).StatusCode);
        }
        await factory.DisposeAsync();factory=new NexoFactory(directory);using var restarted=await Admin();
        Assert.Contains("Oficina persistida",WebUtility.HtmlDecode(await restarted.GetStringAsync("/Administracion/Organizaciones/Detalle/"+org.Id)));
        Assert.Contains("De baja",WebUtility.HtmlDecode(await restarted.GetStringAsync("/Administracion/Empleados/Detalle/"+employee.Id)));Assert.Equal(19,await Read(db=>db.Employees.CountAsync()));
    }
}
