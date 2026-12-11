using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Nexo.Web.Services;

namespace Nexo.Web.Pages.Administracion;

[Authorize(Roles = Nexo.Web.Data.DemoAccounts.AdministratorRole)]
public abstract class CatalogPageModel : PageModel
{
    protected IActionResult? Report(CatalogResult result)
    {
        if (result.Missing) return NotFound();
        foreach (var error in result.Errors)
            ModelState.AddModelError(error.Field.Length == 0 ? "" : "Input." + error.Field, error.Message);
        if (result.Conflict) Response.StatusCode = StatusCodes.Status409Conflict;
        return null;
    }
}
