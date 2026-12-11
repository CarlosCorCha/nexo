using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Services;

namespace Nexo.Web.Pages.Administracion.Equipos;

public sealed class EditarModel(ApplicationDbContext db, CatalogService service) : CatalogPageModel
{
    [BindProperty] public TeamInput Input { get; set; } = new();
    public List<Choice> Organizations { get; private set; } = [];
    public async Task<IActionResult> OnGetAsync(long? id)
    {
        if (id is not null)
        {
            var entity = await db.Teams.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
            if (entity is null) return NotFound();
            if (!entity.IsActive) return RedirectToPage("Detalle", new { id });
            Input = new() { OrganizationId = entity.OrganizationId, Code = entity.Code, Name = entity.Name, Revision = entity.Revision };
        }
        else Input.OrganizationId = await db.Organizations.Where(x => x.IsActive).Select(x => x.Id).SingleOrDefaultAsync();
        await LoadChoicesAsync();
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(long? id)
    {
        if (!ModelState.IsValid) { await LoadChoicesAsync(); return Page(); }
        var result = await service.SaveTeamAsync(User, id, Input);
        if (!result.Succeeded)
        {
            if (Report(result) is { } error) return error;
            await LoadChoicesAsync(); return Page();
        }
        TempData["CatalogMessage"] = id is null ? "Equipo creado." : "Cambios del equipo guardados.";
        return RedirectToPage("Detalle", new { id = result.Id });
    }
    private async Task LoadChoicesAsync() => Organizations = await db.Organizations.AsNoTracking()
        .Where(x => x.IsActive || x.Id == Input.OrganizationId).Select(x => new Choice(x.Id, x.Name)).ToListAsync();
    public sealed record Choice(long Id, string Name);
}
