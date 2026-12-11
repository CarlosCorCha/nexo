using System.ComponentModel.DataAnnotations;
using Nexo.Web.Pages.Acceso;

namespace Nexo.UnitTests;

[Trait("Category", "Unit")]
public sealed class LoginInputTests
{
    [Theory]
    [InlineData("carlos", "demo")]
    [InlineData("carlos@nexo.local", "demo")]
    public void Nonempty_values_are_validated_without_authenticating_the_account(string user, string password)
    {
        var model = new EntrarModel.InputModel { UserName = user, Password = password };
        Assert.True(Validator.TryValidateObject(model, new ValidationContext(model), [], validateAllProperties: true));
    }

    [Theory]
    [InlineData(nameof(EntrarModel.InputModel.UserName), "")]
    [InlineData(nameof(EntrarModel.InputModel.UserName), "   ")]
    [InlineData(nameof(EntrarModel.InputModel.Password), "")]
    [InlineData(nameof(EntrarModel.InputModel.Password), "   ")]
    public void Missing_fields_are_rejected_on_the_server_with_the_correct_field(string property, string value)
    {
        var model = new EntrarModel.InputModel { UserName = "carlos", Password = "demo" };
        if (property == nameof(model.UserName)) model.UserName = value; else model.Password = value;
        var errors = new List<ValidationResult>();
        Assert.False(Validator.TryValidateObject(model, new ValidationContext(model), errors, validateAllProperties: true));
        Assert.Contains(errors, x => x.MemberNames.Contains(property));
    }

    [Theory]
    [InlineData(nameof(EntrarModel.InputModel.UserName), 256, true)]
    [InlineData(nameof(EntrarModel.InputModel.UserName), 257, false)]
    [InlineData(nameof(EntrarModel.InputModel.Password), 256, true)]
    [InlineData(nameof(EntrarModel.InputModel.Password), 257, false)]
    public void Field_lengths_accept_the_limit_and_reject_the_next_character(string property, int length, bool expected)
    {
        var model = new EntrarModel.InputModel { UserName = "carlos", Password = "demo" };
        if (property == nameof(model.UserName)) model.UserName = new string('a', length); else model.Password = new string('a', length);
        Assert.Equal(expected, Validator.TryValidateObject(model, new ValidationContext(model), [], validateAllProperties: true));
    }
}
