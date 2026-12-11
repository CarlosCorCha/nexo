using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Domain;
using Nexo.Web.Services;

namespace Nexo.Web.Pages.Administracion.Organizaciones;

public sealed class DetalleModel(ApplicationDbContext db, CatalogService service) : CatalogPageModel
{
    public Organization Organization { get; private set; } = null!;
    [BindProperty] public int Revision { get; set; }
    public async Task<IActionResult> OnGetAsync(long id) => await LoadAsync(id) ? Page() : NotFound();
    public async Task<IActionResult> OnPostBajaAsync(long id)
    {
        if (!ModelState.IsValid) { if (!await LoadAsync(id)) return NotFound(); return Page(); }
        var result = await service.DeactivateOrganizationAsync(User, id, Revision);
        if (result.Succeeded) { TempData["CatalogMessage"] = "Organización dada de baja. Se conserva el historial."; return RedirectToPage(new { id }); }
        if (Report(result) is { } error) return error;
        return await LoadAsync(id) ? Page() : NotFound();
    }
    private async Task<bool> LoadAsync(long id)
    {
        var entity = await db.Organizations.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return false;
        Organization = entity; Revision = entity.Revision; return true;
    }
}
