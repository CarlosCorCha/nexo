using System.Net;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nexo.Testing;
using Nexo.Web.Data;
using Reqnroll;

namespace Nexo.AcceptanceTests.Steps;

[Binding]
public sealed class EquiposSteps
{
    private readonly string directory=Path.Combine(Path.GetTempPath(),"nexo-team-acceptance-"+Guid.NewGuid().ToString("N"));
    private NexoFactory? factory;
    private HttpClient? client;
    private HttpResponseMessage? response;
    private async Task<T> Read<T>(Func<ApplicationDbContext,Task<T>> action)
    {
        await using var scope=factory!.Services.CreateAsyncScope();return await action(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
    }
    private async Task<HttpResponseMessage> Post(string path,Dictionary<string,string> fields)
    {
        fields["__RequestVerificationToken"]=await NexoFactory.TokenAsync(client!,"/Perfil");return await client!.PostAsync(path,new FormUrlEncodedContent(fields));
    }
    [Given("un catálogo de equipos con sesión de {string}")]
    public async Task Start(string user)
    {
        factory=new NexoFactory(directory);client=factory.Browser();
        Assert.Equal(HttpStatusCode.Redirect,(await NexoFactory.LoginAsync(client,user,user=="ana"?"Nexo.Ana2026!":"Nexo.Carlos2026!")).StatusCode);
    }
    [When("registro el equipo {string} con nombre {string}")]
    public async Task Create(string code,string name)=>response=await Post("/Administracion/Equipos/Editar",new(){["Input.OrganizationId"]=(await Read(db=>db.Organizations.Select(x=>x.Id).SingleAsync())).ToString(),["Input.Code"]=code,["Input.Name"]=name});
    [Then("el equipo queda guardado sin miembros ni cuentas nuevas")]
    public async Task Created()
    {
        Assert.Equal(HttpStatusCode.Redirect,response!.StatusCode);
        Assert.True(await Read(db=>db.Teams.AnyAsync(x=>x.Code=="NUEVO"&&x.Name=="Equipo de Sevilla"&&x.IsActive)));
        Assert.Equal(2,await Read(db=>db.TeamMemberships.CountAsync()));Assert.Equal(2,await Read(db=>db.Users.CountAsync()));
    }
    [Then("el servidor deniega el alta del equipo y conserva los datos")]
    public async Task Denied()
    {
        Assert.Contains("/Acceso/Denegado",response!.Headers.Location!.ToString());Assert.Equal(1,await Read(db=>db.Teams.CountAsync()));
    }
    [When("solicito la baja del equipo Nexo")]
    public async Task Deactivate()
    {
        var t=await Read(db=>db.Teams.AsNoTracking().SingleAsync());response=await Post($"/Administracion/Equipos/Detalle/{t.Id}?handler=Baja",new(){["Revision"]=t.Revision.ToString()});
    }
    [Then("la baja del equipo se bloquea y Carlos y Ana conservan su pertenencia")]
    public async Task Blocked()
    {
        Assert.Equal(HttpStatusCode.OK,response!.StatusCode);Assert.Contains("pertenencias activas",WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
        Assert.True(await Read(db=>db.Teams.Select(x=>x.IsActive).SingleAsync()));Assert.Equal(2,await Read(db=>db.TeamMemberships.CountAsync(x=>x.IsActive)));
    }
    [AfterScenario]
    public async Task Cleanup()
    {
        client?.Dispose();if(factory is not null)await factory.DisposeAsync();SqliteConnection.ClearAllPools();
        Assert.StartsWith(Path.GetFullPath(Path.GetTempPath()),Path.GetFullPath(directory),StringComparison.OrdinalIgnoreCase);
        if(Directory.Exists(directory))Directory.Delete(directory,recursive:true);
    }
}
