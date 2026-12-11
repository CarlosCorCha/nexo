namespace Nexo.Web.Infrastructure;

/// <summary>Reglas de configuración del arranque local, sin iniciar servicios ni abrir ventanas.</summary>
public static class LocalStartupConfiguration
{
    public static int Port(IConfiguration configuration)
    {
        var configured = configuration["NEXO_PORT"] ?? configuration["Nexo:Port"] ?? "5187";
        if (!int.TryParse(configured, out var port) || port is < 1 or > 65535)
            throw new InvalidOperationException("El puerto configurado debe estar entre 1 y 65535.");
        return port;
    }

    public static bool OpensBrowser(IConfiguration configuration, bool isTesting) =>
        !isTesting && configuration.GetValue("Nexo:OpenBrowser", true)
        && configuration["NEXO_OPEN_BROWSER"] != "0";
}
