using System.Globalization;
using Nexo.Web.Infrastructure;

namespace Nexo.UnitTests;

[Trait("Category", "Unit")]
public sealed class OfficeTimeTests
{
    [Fact]
    public void Missing_access_is_presented_as_missing_instead_of_an_invented_date() =>
        Assert.Equal("Todavía no ha accedido", OfficeTime.Format(null));

    [Theory]
    [InlineData("2026-01-15T12:00:00+00:00", "15/01/2026 · 13:00")]
    [InlineData("2026-07-15T12:00:00+00:00", "15/07/2026 · 14:00")]
    [InlineData("2026-01-15T23:45:00+00:00", "16/01/2026 · 00:45")]
    [InlineData("2026-07-15T22:45:00+00:00", "16/07/2026 · 00:45")]
    [InlineData("2026-03-29T00:59:00+00:00", "29/03/2026 · 01:59")]
    [InlineData("2026-03-29T01:00:00+00:00", "29/03/2026 · 03:00")]
    [InlineData("2026-10-25T00:59:00+00:00", "25/10/2026 · 02:59")]
    [InlineData("2026-10-25T01:00:00+00:00", "25/10/2026 · 02:00")]
    [InlineData("2026-01-15T12:00:00+02:00", "15/01/2026 · 11:00")]
    public void Stored_instant_is_shown_in_Madrid_including_date_and_DST_boundaries(string instant, string expected)
    {
        var stored = DateTimeOffset.Parse(instant, CultureInfo.InvariantCulture);
        Assert.Equal(expected, OfficeTime.Format(stored));
    }

    [Theory]
    [InlineData("en-US")]
    [InlineData("ar-SA")]
    public void Display_format_does_not_change_with_the_machine_culture(string culture)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            var instant = new DateTimeOffset(2026, 1, 15, 12, 7, 0, TimeSpan.Zero);
            Assert.Equal("15/01/2026 · 13:07", OfficeTime.Format(instant));
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }
}
