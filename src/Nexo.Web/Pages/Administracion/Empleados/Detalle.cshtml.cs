using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Domain;
using Nexo.Web.Services;

namespace Nexo.Web.Pages.Administracion.Empleados;

public sealed class DetalleModel(ApplicationDbContext db, CatalogService service) : CatalogPageModel
{
    public Employee Employee { get; private set; } = null!;
    public string OrganizationName { get; private set; } = "";
    public string DepartmentName { get; private set; } = "Sin departamento";
    public int HistoricalRequests { get; private set; }
    [BindProperty] public int Revision { get; set; }
    public async Task<IActionResult> OnGetAsync(long id) => await LoadAsync(id) ? Page() : NotFound();
    public async Task<IActionResult> OnPostBajaAsync(long id)
    {
        if (!ModelState.IsValid) { if (!await LoadAsync(id)) return NotFound(); return Page(); }
        var result = await service.DeactivateEmployeeAsync(User, id, Revision);
        if (result.Succeeded) { TempData["CatalogMessage"] = "Empleado dado de baja. Se conserva el historial."; return RedirectToPage(new { id }); }
        if (Report(result) is { } error) return error;
        return await LoadAsync(id) ? Page() : NotFound();
    }
    private async Task<bool> LoadAsync(long id)
    {
        var entity = await db.Employees.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return false;
        Employee = entity; Revision = entity.Revision;
        OrganizationName = await db.Organizations.Where(x => x.Id == entity.OrganizationId).Select(x => x.Name).SingleAsync();
        DepartmentName = await db.Departments.Where(x => x.Id == entity.DepartmentId).Select(x => x.Name).SingleOrDefaultAsync() ?? "Sin departamento";
        HistoricalRequests = await db.ReservationRequests.CountAsync(x => x.EmployeeId == id);
        return true;
    }
}
