using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nexo.Testing;
using Nexo.Web.Data;
using Nexo.Web.Domain;

namespace Nexo.Web.Tests;

[Trait("Category", "Integration")]
public sealed class CatalogUsabilityTests : IAsyncLifetime
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "nexo-usability-" + Guid.NewGuid().ToString("N"));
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
    private static string Element(string html, string tag, string attribute, string value) =>
        Regex.Match(html, $"<{tag}\\b(?=[^>]*\\b{attribute}=\"{Regex.Escape(value)}\")[^>]*>", RegexOptions.Singleline).Value;

    [Theory]
    [InlineData("Organizaciones", "")]
    [InlineData("Organizaciones", "/Editar/1")]
    [InlineData("Organizaciones", "/Detalle/1")]
    [InlineData("Empleados", "")]
    [InlineData("Empleados", "/Editar/1")]
    [InlineData("Empleados", "/Detalle/1")]
    [InlineData("Equipos", "")]
    [InlineData("Equipos", "/Editar/1")]
    [InlineData("Equipos", "/Detalle/1")]
    public async Task Every_catalog_screen_has_three_direct_links_and_one_current_section(string catalog, string suffix)
    {
        using var client = await Admin(); var html = await client.GetStringAsync($"/Administracion/{catalog}{suffix}");
        var nav = Regex.Match(html, "<nav class=\"catalog-tabs\".*?</nav>", RegexOptions.Singleline).Value;
        Assert.NotEmpty(nav); Assert.Equal(3, Regex.Matches(nav, "<a ").Count);
        Assert.Single(Regex.Matches(nav, "aria-current=\"page\""));
        Assert.Contains("aria-current=\"page\"", Element(nav, "a", "href", "/Administracion/" + catalog));
    }

    [Theory]
    [InlineData("Empleados")]
    [InlineData("Equipos")]
    public async Task Invalid_code_is_associated_with_its_message_and_other_values_are_preserved(string catalog)
    {
        using var client = await Admin(); var fields = new Dictionary<string, string>
        {
            ["Input.OrganizationId"] = "1", ["Input.Code"] = "INVALIDO!", ["Input.Name"] = "Nombre conservado",
            ["Input.DisplayName"] = "Nombre conservado", ["Input.Email"] = "prueba@nexo.local",
            ["__RequestVerificationToken"] = await NexoFactory.TokenAsync(client, "/Perfil")
        };
        var response = await client.PostAsync($"/Administracion/{catalog}/Editar", new FormUrlEncodedContent(fields));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync(); var input = Element(html, "input", "name", "Input.Code");
        Assert.Contains("aria-invalid=\"true\"", input);
        Assert.Contains("-help Input_Code-error\"", input);
        Assert.Contains("value=\"INVALIDO!\"", input);
        var error = Regex.Match(html, "<span[^>]*id=\"Input_Code-error\"[^>]*>(.*?)</span>", RegexOptions.Singleline);
        Assert.Contains("Usa de 1 a 24", WebUtility.HtmlDecode(error.Groups[1].Value));
        Assert.Contains("value=\"Nombre conservado\"", html);
        Assert.NotEmpty(NexoFactory.ValidationErrors(html));
        Assert.DoesNotContain("data-field-error=", html);
    }

    [Theory]
    [InlineData("Empleados")]
    [InlineData("Equipos")]
    public async Task Editing_organization_is_read_only_and_tampering_does_not_change_the_stored_relation(string catalog)
    {
        using var client = await Admin();
        await Read(async db => { db.Organizations.Add(new Organization { Name = "Otra organización", IsActive = false }); await db.SaveChangesAsync(); return true; });
        var fields = new Dictionary<string, string>
        {
            ["Input.OrganizationId"] = "2", ["Input.Code"] = "VALIDO", ["Input.Name"] = "Conservado",
            ["Input.DisplayName"] = "Conservado", ["Input.Email"] = "prueba@nexo.local", ["Input.Revision"] = "1",
            ["__RequestVerificationToken"] = await NexoFactory.TokenAsync(client, "/Perfil")
        };
        var originalName = await Read(db => db.Organizations.Where(x => x.Id == 1).Select(x => x.Name).SingleAsync());
        var initial = await client.GetStringAsync($"/Administracion/{catalog}/Editar/1");
        Assert.Empty(Element(initial, "select", "name", "Input.OrganizationId"));
        Assert.Contains("type=\"hidden\"", Element(initial, "input", "name", "Input.OrganizationId"));
        var response = await client.PostAsync($"/Administracion/{catalog}/Editar/1", new FormUrlEncodedContent(fields));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());
        Assert.Contains($"aria-labelledby=\"organization-label\">{originalName}</p>", html);
        Assert.DoesNotContain(">Otra organización</p>", html);
        Assert.NotEmpty(NexoFactory.ValidationErrors(html));
        var storedOrganization = catalog == "Empleados"
            ? await Read(db => db.Employees.Where(x => x.Id == 1).Select(x => x.OrganizationId).SingleAsync())
            : await Read(db => db.Teams.Where(x => x.Id == 1).Select(x => x.OrganizationId).SingleAsync());
        Assert.Equal(1, storedOrganization);
    }

    [Theory]
    [InlineData("Organizaciones")]
    [InlineData("Empleados")]
    [InlineData("Equipos")]
    public async Task Deactivation_is_inside_a_closed_named_confirmation_and_get_does_not_write(string catalog)
    {
        using var client = await Admin();
        var html = await client.GetStringAsync($"/Administracion/{catalog}/Detalle/1");
        var confirmation = Regex.Match(html, "<details class=\"baja-confirmation\">(.*?)</details>", RegexOptions.Singleline);
        Assert.True(confirmation.Success); Assert.Contains("Confirmar baja", confirmation.Value);
        Assert.Contains("¿Dar de baja", WebUtility.HtmlDecode(confirmation.Value));
        Assert.Contains("<noscript>", confirmation.Value); Assert.Contains("__RequestVerificationToken", confirmation.Value);
        Assert.DoesNotContain(" open", confirmation.Value);
        Assert.True(await Read(db => db.Organizations.Where(x => x.Id == 1).Select(x => x.IsActive).SingleAsync()));
        Assert.True(await Read(db => db.Employees.Where(x => x.Id == 1).Select(x => x.IsActive).SingleAsync()));
        Assert.True(await Read(db => db.Teams.Where(x => x.Id == 1).Select(x => x.IsActive).SingleAsync()));
    }
}
