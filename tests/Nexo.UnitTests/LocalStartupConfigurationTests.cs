using Microsoft.Extensions.Configuration;
using Nexo.Web.Infrastructure;

namespace Nexo.UnitTests;

[Trait("Category", "Unit")]
public sealed class LocalStartupConfigurationTests
{
    private static IConfiguration Configuration(params (string Key, string? Value)[] values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values.ToDictionary(x => x.Key, x => x.Value)).Build();

    [Fact]
    public void Missing_port_uses_the_documented_local_address() =>
        Assert.Equal(5187, LocalStartupConfiguration.Port(Configuration()));

    [Theory]
    [InlineData("1", 1)]
    [InlineData("65535", 65535)]
    [InlineData("5191", 5191)]
    public void Configured_valid_port_including_both_limits_is_preserved(string value, int expected) =>
        Assert.Equal(expected, LocalStartupConfiguration.Port(Configuration(("Nexo:Port", value))));

    [Fact]
    public void Environment_override_takes_precedence_over_the_settings_file() =>
        Assert.Equal(5192, LocalStartupConfiguration.Port(Configuration(("Nexo:Port", "5191"), ("NEXO_PORT", "5192"))));

    [Fact]
    public void Invalid_file_value_is_not_read_when_a_valid_override_exists() =>
        Assert.Equal(5188, LocalStartupConfiguration.Port(Configuration(("Nexo:Port", "invalid"), ("NEXO_PORT", "5188"))));

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("65536")]
    [InlineData("2147483648")]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData(" ")]
    public void Invalid_override_is_rejected_even_when_the_settings_file_has_a_valid_port(string value)
    {
        var config = Configuration(("Nexo:Port", "5187"), ("NEXO_PORT", value));
        var error = Assert.Throws<InvalidOperationException>(() => LocalStartupConfiguration.Port(config));
        Assert.Equal("El puerto configurado debe estar entre 1 y 65535.", error.Message);
    }

    [Theory]
    [InlineData(false, null, null, true)]
    [InlineData(false, "true", null, true)]
    [InlineData(false, "false", null, false)]
    [InlineData(false, null, "0", false)]
    [InlineData(false, "true", "0", false)]
    [InlineData(false, "false", "1", false)]
    [InlineData(false, "true", "1", true)]
    [InlineData(true, null, null, false)]
    [InlineData(true, "true", "1", false)]
    [InlineData(true, "invalid", null, false)]
    public void Browser_opening_respects_testing_and_both_existing_opt_outs(bool testing, string? setting, string? environment, bool expected)
    {
        var config = Configuration(("Nexo:OpenBrowser", setting), ("NEXO_OPEN_BROWSER", environment));
        Assert.Equal(expected, LocalStartupConfiguration.OpensBrowser(config, testing));
    }
}
