using System.Net;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nexo.Testing;
using Nexo.Web.Data;
using Reqnroll;

namespace Nexo.AcceptanceTests.Steps;

[Binding]
public sealed class CatalogosSteps
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "nexo-catalog-acceptance-" + Guid.NewGuid().ToString("N"));
    private NexoFactory? factory;
    private HttpClient? client;
    private HttpResponseMessage? response;
    private long organizationId;
    private string employeeCode = "";
    private async Task<T> Read<T>(Func<ApplicationDbContext,Task<T>> action)
    {
        await using var scope = factory!.Services.CreateAsyncScope();
        return await action(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }
    private async Task<HttpResponseMessage> Post(string path, Dictionary<string,string> data)
    {
        data["__RequestVerificationToken"] = await NexoFactory.TokenAsync(client!,"/Perfil");
        return await client!.PostAsync(path,new FormUrlEncodedContent(data));
    }
    [Given("un catálogo nuevo con sesión de {string}")]
    public async Task Start(string user)
    {
        factory = new NexoFactory(directory); client = factory.Browser();
        var password = user == "ana" ? "Nexo.Ana2026!" : "Nexo.Carlos2026!";
        Assert.Equal(HttpStatusCode.Redirect,(await NexoFactory.LoginAsync(client,user,password)).StatusCode);
        organizationId = await Read(db=>db.Organizations.Select(x=>x.Id).SingleAsync());
    }
    [When("doy de alta el empleado con código {string}")]
    public async Task Create(string code)
    {
        employeeCode=code;
        response=await Post("/Administracion/Empleados/Editar",new(){["Input.OrganizationId"]=organizationId.ToString(),["Input.Code"]=code,["Input.DisplayName"]="Persona de prueba",["Input.Email"]="prueba@nexo.local"});
    }
    [Then("existe el empleado sin cuenta vinculada y siguen existiendo dos cuentas")]
    public async Task Created()
    {
        Assert.Equal(HttpStatusCode.Redirect,response!.StatusCode);
        Assert.Null(await Read(db=>db.Employees.Where(x=>x.Code==employeeCode).Select(x=>x.UserAccountId).SingleAsync()));
        Assert.Equal(20,await Read(db=>db.Employees.CountAsync()));Assert.Equal(2,await Read(db=>db.Users.CountAsync()));
    }
    [Then("el servidor deniega la operación y el catálogo permanece sin cambios")]
    public async Task Denied()
    {
        Assert.Equal(HttpStatusCode.Redirect,response!.StatusCode);Assert.Contains("/Acceso/Denegado",response.Headers.Location!.ToString());
        Assert.Equal(19,await Read(db=>db.Employees.CountAsync()));Assert.False(await Read(db=>db.Employees.AnyAsync(x=>x.Code==employeeCode)));
    }
    [When("solicito la baja de Carlos con el formulario válido")]
    public async Task Deactivate()
    {
        var employee=await Read(db=>db.Employees.AsNoTracking().SingleAsync(x=>x.Code=="EMP001"));
        response=await Post("/Administracion/Empleados/Detalle/"+employee.Id+"?handler=Baja",new(){["Revision"]=employee.Revision.ToString()});
    }
    [Then("la baja queda bloqueada y se conservan el empleado y sus solicitudes")]
    public async Task Blocked()
    {
        Assert.Equal(HttpStatusCode.OK,response!.StatusCode);Assert.Contains("No se puede dar de baja",WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
        Assert.True(await Read(db=>db.Employees.Where(x=>x.Code=="EMP001").Select(x=>x.IsActive).SingleAsync()));Assert.Equal(20,await Read(db=>db.ReservationRequests.CountAsync()));
    }
    [When("cambio el nombre de la organización a {string}")]
    public async Task Rename(string name)
    {
        var revision=await Read(db=>db.Organizations.Select(x=>x.Revision).SingleAsync());
        response=await Post("/Administracion/Organizaciones/Editar/"+organizationId,new(){["Input.Name"]=name,["Input.Revision"]=revision.ToString()});Assert.Equal(HttpStatusCode.Redirect,response.StatusCode);
    }
    [When("reinicio el servidor del catálogo con la misma carpeta")]
    public async Task Restart()
    {
        client!.Dispose();await factory!.DisposeAsync();factory=new NexoFactory(directory);client=factory.Browser();
        Assert.Equal(HttpStatusCode.Redirect,(await NexoFactory.LoginAsync(client,"ana","Nexo.Ana2026!")).StatusCode);
    }
    [Then("la organización conserva el identificador y el nombre {string}")]
    public async Task Preserved(string name)
    {
        var org=await Read(db=>db.Organizations.AsNoTracking().SingleAsync());Assert.Equal(organizationId,org.Id);Assert.Equal(name,org.Name);
        Assert.Contains(name,WebUtility.HtmlDecode(await client!.GetStringAsync("/Administracion/Organizaciones/Detalle/"+organizationId)));
    }
    [AfterScenario]
    public async Task Cleanup()
    {
        client?.Dispose();if(factory is not null)await factory.DisposeAsync();SqliteConnection.ClearAllPools();
        Assert.StartsWith(Path.GetFullPath(Path.GetTempPath()),Path.GetFullPath(directory),StringComparison.OrdinalIgnoreCase);
        if(Directory.Exists(directory))Directory.Delete(directory,recursive:true);
    }
}
