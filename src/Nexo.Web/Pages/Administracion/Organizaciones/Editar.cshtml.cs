using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Services;

namespace Nexo.Web.Pages.Administracion.Organizaciones;

public sealed class EditarModel(ApplicationDbContext db, CatalogService service) : CatalogPageModel
{
    [BindProperty] public OrganizationInput Input { get; set; } = new();
    public async Task<IActionResult> OnGetAsync(long? id)
    {
        if (id is null) return Page();
        var entity = await db.Organizations.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return NotFound();
        if (!entity.IsActive) return RedirectToPage("Detalle", new { id });
        Input = new() { Name = entity.Name, Revision = entity.Revision };
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(long? id)
    {
        if (!ModelState.IsValid) return Page();
        var result = await service.SaveOrganizationAsync(User, id, Input);
        if (!result.Succeeded) return Report(result) ?? Page();
        TempData["CatalogMessage"] = id is null ? "Organización creada." : "Cambios de organización guardados.";
        return RedirectToPage("Detalle", new { id = result.Id });
    }
}
