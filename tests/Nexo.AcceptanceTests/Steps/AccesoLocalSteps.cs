using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Nexo.Testing;
using Nexo.Web.Pages.Acceso;
using Reqnroll;

namespace Nexo.AcceptanceTests.Steps;

[Binding]
public sealed class AccesoLocalSteps
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "nexo-acceptance-" + Guid.NewGuid().ToString("N"));
    private NexoFactory? factory;
    private HttpClient? client;
    private HttpResponseMessage? response;
    private string cookie = "";
    private string lastAccess = "";
    private string profile = "";

    private HttpClient Client => client ?? throw new InvalidOperationException("El escenario debe preparar Nexo antes de actuar.");

    [Given("que Nexo utiliza una carpeta de datos nueva")]
    public void NewDataDirectory()
    {
        Assert.Null(factory);
        factory = new NexoFactory(directory);
        client = factory.Browser();
    }

    [Given("que he iniciado sesión como {string}")]
    public async Task Authenticated(string user)
    {
        NewDataDirectory();
        await Login(user);
    }

    [When("inicio sesión como {string} con la contraseña de demostración")]
    public async Task Login(string user)
    {
        var password = user switch { "carlos" => "Nexo.Carlos2026!", "ana" => "Nexo.Ana2026!", _ => throw new ArgumentOutOfRangeException(nameof(user)) };
        response = await NexoFactory.LoginAsync(Client, user, password);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        cookie = response.Headers.GetValues("Set-Cookie").Single(x => x.StartsWith("Nexo.Sesion=", StringComparison.Ordinal)).Split(';')[0];
    }

    [Then("mi perfil muestra el rol {string} y mi correo {string}")]
    public async Task OwnProfile(string role, string email)
    {
        var result = await Client.GetAsync("/Perfil");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        var html = WebUtility.HtmlDecode(await result.Content.ReadAsStringAsync());
        Assert.Contains(role, html);
        Assert.Contains(email, html);
    }

    [When("abro directamente Administración")]
    public async Task OpenAdministration() => response = await Client.GetAsync("/Administracion");

    [Then("recibo acceso denegado sin datos de administración")]
    public async Task AdministrationDenied()
    {
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Acceso/Denegado", response.Headers.Location!.ToString());
        var denied = await Client.GetAsync(response.Headers.Location);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.DoesNotContain("Perfiles de demostración", WebUtility.HtmlDecode(await denied.Content.ReadAsStringAsync()));
    }

    [When("intento entrar como Carlos con una contraseña incorrecta")]
    public async Task WrongPassword() => response = await NexoFactory.LoginAsync(Client, "carlos", "incorrecta");

    [Then("aparece el mensaje genérico de credenciales")]
    public async Task GenericError()
    {
        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(EntrarModel.InvalidCredentials, NexoFactory.ValidationErrors(await response.Content.ReadAsStringAsync()));
    }

    [Then("el perfil continúa exigiendo autenticación")]
    public async Task ProfileRequiresLogin()
    {
        var result = await Client.GetAsync("/Perfil");
        Assert.Equal(HttpStatusCode.Redirect, result.StatusCode);
        Assert.StartsWith("http://localhost/Acceso/Entrar", result.Headers.Location!.ToString());
    }

    [When("cierro la sesión con el formulario válido")]
    public async Task Logout()
    {
        var token = await NexoFactory.TokenAsync(Client, "/Perfil");
        var result = await Client.PostAsync("/Acceso/Salir", new FormUrlEncodedContent(new Dictionary<string, string> { ["__RequestVerificationToken"] = token }));
        Assert.Equal(HttpStatusCode.Redirect, result.StatusCode);
    }

    [Given("he consultado mi perfil y su último acceso guardado")]
    public async Task RememberProfile()
    {
        profile = WebUtility.HtmlDecode(await Client.GetStringAsync("/Perfil"));
        lastAccess = DisplayedLastAccess(profile);
    }

    [When("reinicio Nexo con la misma carpeta de datos")]
    public async Task Restart()
    {
        Client.Dispose();
        await factory!.DisposeAsync();
        factory = new NexoFactory(directory);
        client = factory.Browser(handleCookies: false);
        Client.DefaultRequestHeaders.Add("Cookie", cookie);
    }

    [Then("consulto mi perfil sin autenticarme otra vez")]
    public async Task ReadAfterRestart()
    {
        var result = await Client.GetAsync("/Perfil");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
        profile = WebUtility.HtmlDecode(await result.Content.ReadAsStringAsync());
        Assert.Contains("carlos@nexo.local", profile);
    }

    [Then("se conserva el último acceso mostrado antes del reinicio")]
    public void LastAccessUnchanged() => Assert.Equal(lastAccess, DisplayedLastAccess(profile));

    private static string DisplayedLastAccess(string html)
    {
        var match = Regex.Match(html, @"Último acceso guardado</dt><dd>([^<]+)<small>");
        Assert.True(match.Success, "El perfil debe mostrar un último acceso guardado.");
        Assert.Matches(@"\d{2}/\d{2}/\d{4} · \d{2}:\d{2}", match.Groups[1].Value);
        return match.Groups[1].Value;
    }

    [AfterScenario]
    public async Task CleanUp()
    {
        client?.Dispose();
        if (factory is not null) await factory.DisposeAsync();
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
    }
}
