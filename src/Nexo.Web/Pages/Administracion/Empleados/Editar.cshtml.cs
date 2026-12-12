using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Services;

namespace Nexo.Web.Pages.Administracion.Empleados;

public sealed class EditarModel(ApplicationDbContext db, CatalogService service) : CatalogPageModel
{
    [BindProperty] public EmployeeInput Input { get; set; } = new();
    public string? ExistingOrganizationName { get; private set; }
    public List<Choice> Organizations { get; private set; } = [];
    public List<Choice> Departments { get; private set; } = [];
    public async Task<IActionResult> OnGetAsync(long? id)
    {
        if (id is not null)
        {
            var entity = await db.Employees.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
            if (entity is null) return NotFound();
            if (!entity.IsActive) return RedirectToPage("Detalle", new { id });
            Input = new() { OrganizationId = entity.OrganizationId, DepartmentId = entity.DepartmentId, Code = entity.Code, DisplayName = entity.DisplayName, Email = entity.Email, Revision = entity.Revision };
        }
        else Input.OrganizationId = await db.Organizations.Where(x => x.IsActive).Select(x => x.Id).SingleOrDefaultAsync();
        await LoadChoicesAsync(id);
        return Page();
    }
    public async Task<IActionResult> OnPostAsync(long? id)
    {
        if (!ModelState.IsValid) { await LoadChoicesAsync(id); return Page(); }
        var result = await service.SaveEmployeeAsync(User, id, Input);
        if (!result.Succeeded)
        {
            if (Report(result) is { } error) return error;
            await LoadChoicesAsync(id); return Page();
        }
        TempData["CatalogMessage"] = id is null ? "Empleado creado. No se ha creado una cuenta de acceso." : "Cambios del empleado guardados.";
        return RedirectToPage("Detalle", new { id = result.Id });
    }
    private async Task LoadChoicesAsync(long? id)
    {
        ExistingOrganizationName = id is null ? null : await (from employee in db.Employees.AsNoTracking()
            join organization in db.Organizations on employee.OrganizationId equals organization.Id
            where employee.Id == id select organization.Name).SingleOrDefaultAsync();
        Organizations = await db.Organizations.AsNoTracking().Where(x => x.IsActive || x.Id == Input.OrganizationId).Select(x => new Choice(x.Id, x.Name)).ToListAsync();
        Departments = await db.Departments.AsNoTracking().Where(x => x.OrganizationId == Input.OrganizationId && x.IsActive).OrderBy(x => x.Name).Select(x => new Choice(x.Id, x.Name)).ToListAsync();
    }
    public sealed record Choice(long Id, string Name);
}
