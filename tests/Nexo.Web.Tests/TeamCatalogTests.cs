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
public sealed class TeamCatalogTests : IAsyncLifetime
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "nexo-team-" + Guid.NewGuid().ToString("N"));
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
    private async Task<Dictionary<string,string>> Fields(string code = "NUEVO", string name = "Equipo de prueba") => new()
    {
        ["Input.OrganizationId"] = (await Read(db => db.Organizations.Where(x => x.IsActive).Select(x => x.Id).SingleAsync())).ToString(),
        ["Input.Code"] = code, ["Input.Name"] = name
    };
    private static ClaimsPrincipal Actor(string role) => new(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "test"), new Claim(ClaimTypes.Role, role)], "Test"));

    [Theory]
    [InlineData("/Administracion/Equipos")]
    [InlineData("/Administracion/Equipos/Editar")]
    [InlineData("/Administracion/Equipos/Editar/1")]
    [InlineData("/Administracion/Equipos/Detalle/1")]
    public async Task Every_team_read_requires_an_administrator(string path)
    {
        using var anonymous = factory.Browser();
        Assert.Contains("/Acceso/Entrar", (await anonymous.GetAsync(path)).Headers.Location!.ToString());
        using var employee = factory.Browser(); await NexoFactory.LoginAsync(employee);
        var denied = await employee.GetAsync(path);
        Assert.Contains("/Acceso/Denegado", denied.Headers.Location!.ToString());
        Assert.DoesNotContain("EMP001", await denied.Content.ReadAsStringAsync());
        using var admin = await Admin(); Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync(path)).StatusCode);
    }

    [Theory]
    [InlineData("/Administracion/Equipos/Editar")]
    [InlineData("/Administracion/Equipos/Editar/1")]
    [InlineData("/Administracion/Equipos/Detalle/1?handler=Baja")]
    public async Task Employee_posts_with_a_valid_token_cannot_modify_teams(string path)
    {
        using var client = factory.Browser(); await NexoFactory.LoginAsync(client);
        var response = await Post(client, path, await Fields());
        Assert.Contains("/Acceso/Denegado", response.Headers.Location!.ToString());
        Assert.Equal(1, await Read(db => db.Teams.CountAsync()));
        Assert.Equal("Equipo Nexo", await Read(db => db.Teams.Select(x => x.Name).SingleAsync()));
        Assert.True(await Read(db => db.Teams.Select(x => x.IsActive).SingleAsync()));
    }

    [Fact]
    public async Task Service_authorization_is_independent_of_page_authorization()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var service = scope.ServiceProvider.GetRequiredService<CatalogService>();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.SaveTeamAsync(Actor(DemoAccounts.EmployeeRole), null, new()));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.DeactivateTeamAsync(new ClaimsPrincipal(), 1, 1));
        Assert.Equal(1, await Read(db => db.Teams.CountAsync()));
    }

    [Fact]
    public async Task Admin_writes_require_antiforgery()
    {
        using var client = await Admin();
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsync("/Administracion/Equipos/Editar",new FormUrlEncodedContent(await Fields()))).StatusCode);
        Assert.Equal(1, await Read(db => db.Teams.CountAsync()));
    }

    [Fact]
    public async Task Team_crud_survives_restart_without_creating_members_or_accounts()
    {
        using var client = await Admin();
        var create = await Post(client,"/Administracion/Equipos/Editar",await Fields("grupo_1"));
        Assert.Equal(HttpStatusCode.Redirect, create.StatusCode);
        var team = await Read(db => db.Teams.AsNoTracking().SingleAsync(x => x.Code == "GRUPO_1"));
        var fields = await Fields("grupo_1", "Equipo actualizado"); fields["Input.Revision"] = team.Revision.ToString();
        Assert.Equal(HttpStatusCode.Redirect, (await Post(client,$"/Administracion/Equipos/Editar/{team.Id}",fields)).StatusCode);
        team = await Read(db => db.Teams.AsNoTracking().SingleAsync(x => x.Id == team.Id));
        Assert.Equal(HttpStatusCode.Redirect, (await Post(client,$"/Administracion/Equipos/Detalle/{team.Id}?handler=Baja",new(){["Revision"]=team.Revision.ToString()})).StatusCode);
        await factory.DisposeAsync(); factory = new NexoFactory(directory);
        using var restarted = await Admin();
        var persisted = await Read(db => db.Teams.AsNoTracking().SingleAsync(x => x.Id == team.Id));
        Assert.Equal("Equipo actualizado", persisted.Name); Assert.False(persisted.IsActive);
        Assert.Equal(2, await Read(db => db.Users.CountAsync())); Assert.Equal(2, await Read(db => db.TeamMemberships.CountAsync()));
        Assert.Contains("De baja", WebUtility.HtmlDecode(await restarted.GetStringAsync($"/Administracion/Equipos/Detalle/{team.Id}")));
    }

    [Fact]
    public async Task Existing_members_are_read_only_and_block_team_deactivation()
    {
        using var client = await Admin(); var team = await Read(db => db.Teams.AsNoTracking().SingleAsync());
        var html = await client.GetStringAsync($"/Administracion/Equipos/Detalle/{team.Id}");
        Assert.Contains("Carlos", html); Assert.Contains("Ana", html); Assert.DoesNotContain("Añadir miembro", html);
        var result = await Post(client,$"/Administracion/Equipos/Detalle/{team.Id}?handler=Baja",new(){["Revision"]=team.Revision.ToString()});
        Assert.Equal(HttpStatusCode.OK,result.StatusCode);
        Assert.Contains("pertenencias activas",WebUtility.HtmlDecode(await result.Content.ReadAsStringAsync()));
        Assert.True(await Read(db => db.Teams.Select(x => x.IsActive).SingleAsync()));
        Assert.Equal(2, await Read(db => db.TeamMemberships.CountAsync()));
    }

    [Fact]
    public async Task Only_inactive_memberships_allow_logical_deletion_and_remain_visible()
    {
        await Read(async db => { foreach(var m in await db.TeamMemberships.ToListAsync())m.IsActive=false;await db.SaveChangesAsync();return true; });
        using var client = await Admin(); var team = await Read(db => db.Teams.AsNoTracking().SingleAsync());
        Assert.Equal(HttpStatusCode.Redirect,(await Post(client,$"/Administracion/Equipos/Detalle/{team.Id}?handler=Baja",new(){["Revision"]=team.Revision.ToString()})).StatusCode);
        Assert.False(await Read(db => db.Teams.Select(x=>x.IsActive).SingleAsync()));
        var html=WebUtility.HtmlDecode(await client.GetStringAsync($"/Administracion/Equipos/Detalle/{team.Id}"));
        Assert.Contains("Carlos",html);Assert.Contains("Histórica",html);Assert.Equal(2,await Read(db=>db.TeamMemberships.CountAsync()));
    }

    [Theory]
    [InlineData("", "Nombre válido")]
    [InlineData("INVALIDO!", "Nombre válido")]
    [InlineData("código", "Nombre válido")]
    [InlineData("1234567890123456789012345", "Nombre válido")]
    [InlineData("VALIDO", "")]
    [InlineData("VALIDO", "   ")]
    public async Task Invalid_input_is_not_saved(string code, string name)
    {
        using var client=await Admin();var response=await Post(client,"/Administracion/Equipos/Editar",await Fields(code,name));
        Assert.Equal(HttpStatusCode.OK,response.StatusCode);Assert.NotEmpty(NexoFactory.ValidationErrors(await response.Content.ReadAsStringAsync()));
        Assert.Equal(1,await Read(db=>db.Teams.CountAsync()));
    }

    [Fact]
    public async Task Invalid_organization_and_long_name_are_rejected_by_the_service()
    {
        await using var scope=factory.Services.CreateAsyncScope();var service=scope.ServiceProvider.GetRequiredService<CatalogService>();
        var org=await Read(db=>db.Organizations.Select(x=>x.Id).SingleAsync());
        Assert.False((await service.SaveTeamAsync(Actor(DemoAccounts.AdministratorRole),null,new(){OrganizationId=org,Code="VALIDO",Name=new string('a',121)})).Succeeded);
        Assert.False((await service.SaveTeamAsync(Actor(DemoAccounts.AdministratorRole),null,new(){OrganizationId=999,Code="VALIDO",Name="Nombre"})).Succeeded);
        Assert.Equal(1,await Read(db=>db.Teams.CountAsync()));
    }

    [Fact]
    public async Task Inactive_organizations_cannot_receive_new_teams()
    {
        var org=await Read(async db=>{var o=new Organization{Name="Histórica",IsActive=false};db.Organizations.Add(o);await db.SaveChangesAsync();return o.Id;});
        using var client=await Admin();var fields=await Fields();fields["Input.OrganizationId"]=org.ToString();
        var response=await Post(client,"/Administracion/Equipos/Editar",fields);
        Assert.Contains("organización activa",WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
        Assert.Equal(1,await Read(db=>db.Teams.CountAsync()));
    }

    [Fact]
    public async Task Two_simultaneous_duplicate_creates_produce_one_team()
    {
        var org=await Read(db=>db.Organizations.Select(x=>x.Id).SingleAsync());
        async Task<CatalogResult> Create()
        {
            await using var scope=factory.Services.CreateAsyncScope();
            return await scope.ServiceProvider.GetRequiredService<CatalogService>().SaveTeamAsync(Actor(DemoAccounts.AdministratorRole),null,new(){OrganizationId=org,Code=" duplicado ",Name="Equipo simultáneo"});
        }
        var results=await Task.WhenAll(Create(),Create());Assert.Single(results,x=>x.Succeeded);Assert.Single(results,x=>!x.Succeeded);
        Assert.Equal(1,await Read(db=>db.Teams.CountAsync(x=>x.Code=="DUPLICADO")));
    }

    [Fact]
    public async Task Inactive_teams_keep_their_code_and_cannot_be_reactivated_or_edited()
    {
        var team=await Read(async db=>{var t=new Team{OrganizationId=await db.Organizations.Select(x=>x.Id).SingleAsync(),Code="PASADO",Name="Historia",IsActive=false};db.Teams.Add(t);await db.SaveChangesAsync();return t;});
        using var client=await Admin();var fields=await Fields("pasado","No guardar");fields["Input.IsActive"]="true";
        var duplicate=await Post(client,"/Administracion/Equipos/Editar",fields);
        Assert.Contains("incluso si está de baja",WebUtility.HtmlDecode(await duplicate.Content.ReadAsStringAsync()));
        fields["Input.Revision"]=team.Revision.ToString();
        Assert.Equal(HttpStatusCode.OK,(await Post(client,$"/Administracion/Equipos/Editar/{team.Id}",fields)).StatusCode);
        var saved=await Read(db=>db.Teams.AsNoTracking().SingleAsync(x=>x.Id==team.Id));Assert.False(saved.IsActive);Assert.Equal("Historia",saved.Name);
        Assert.Equal(HttpStatusCode.Redirect,(await client.GetAsync($"/Administracion/Equipos/Editar/{team.Id}")).StatusCode);
    }

    [Fact]
    public async Task Stale_edit_and_deletion_cannot_overwrite_a_later_revision()
    {
        using var client=await Admin();var team=await Read(db=>db.Teams.AsNoTracking().SingleAsync());
        var fields=await Fields("NEXO","Nombre posterior");fields["Input.Revision"]=team.Revision.ToString();
        Assert.Equal(HttpStatusCode.Redirect,(await Post(client,$"/Administracion/Equipos/Editar/{team.Id}",fields)).StatusCode);
        fields["Input.Name"]="Nombre antiguo";
        Assert.Equal(HttpStatusCode.Conflict,(await Post(client,$"/Administracion/Equipos/Editar/{team.Id}",fields)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await Post(client,$"/Administracion/Equipos/Detalle/{team.Id}?handler=Baja",new(){["Revision"]=team.Revision.ToString()})).StatusCode);
        Assert.Equal("Nombre posterior",await Read(db=>db.Teams.Select(x=>x.Name).SingleAsync()));
    }

    [Fact]
    public async Task Organization_tampering_and_missing_team_ids_do_not_change_data()
    {
        using var client=await Admin();var team=await Read(db=>db.Teams.AsNoTracking().SingleAsync());
        var fields=await Fields("NEXO");fields["Input.Revision"]=team.Revision.ToString();fields["Input.OrganizationId"]="999";
        var result=await Post(client,$"/Administracion/Equipos/Editar/{team.Id}",fields);
        Assert.Contains("No se puede cambiar la organización",WebUtility.HtmlDecode(await result.Content.ReadAsStringAsync()));
        Assert.Equal(team.OrganizationId,await Read(db=>db.Teams.Select(x=>x.OrganizationId).SingleAsync()));
        fields["Input.OrganizationId"]=team.OrganizationId.ToString();
        Assert.Equal(HttpStatusCode.NotFound,(await Post(client,"/Administracion/Equipos/Editar/999",fields)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await Post(client,"/Administracion/Equipos/Detalle/999?handler=Baja",new(){["Revision"]="1"})).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await client.GetAsync("/Administracion/Equipos/Detalle/999")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await client.GetAsync("/Administracion/Equipos/Editar/999")).StatusCode);
    }

    [Fact]
    public async Task Team_names_are_encoded_and_arbitrary_fields_cannot_create_accounts_or_members()
    {
        using var client=await Admin();var fields=await Fields("HTML","<script>alert(1)</script>");
        fields["Input.IsActive"]="false";fields["Input.UserAccountId"]="intruso";fields["Input.Members[0].EmployeeId"]="1";
        var result=await Post(client,"/Administracion/Equipos/Editar",fields);Assert.Equal(HttpStatusCode.Redirect,result.StatusCode);
        var html=await client.GetStringAsync(result.Headers.Location!);
        Assert.DoesNotContain("<script>alert(1)</script>",html);Assert.Contains("&lt;script&gt;",html);
        Assert.True(await Read(db=>db.Teams.Where(x=>x.Code=="HTML").Select(x=>x.IsActive).SingleAsync()));
        Assert.Equal(2,await Read(db=>db.Users.CountAsync()));Assert.Equal(2,await Read(db=>db.TeamMemberships.CountAsync()));
    }

    [Fact]
    public async Task SQLite_rejects_case_equivalent_team_codes_in_direct_writes()
    {
        await using var scope=factory.Services.CreateAsyncScope();var db=scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Teams.Add(new(){OrganizationId=await db.Organizations.Select(x=>x.Id).SingleAsync(),Code=" nexo ",Name="Duplicado"});
        var error=await Assert.ThrowsAsync<DbUpdateException>(()=>db.SaveChangesAsync());
        Assert.Equal(19,Assert.IsType<SqliteException>(error.InnerException).SqliteErrorCode);
    }
}
