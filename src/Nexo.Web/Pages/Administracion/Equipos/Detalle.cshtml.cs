using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Domain;
using Nexo.Web.Services;

namespace Nexo.Web.Pages.Administracion.Equipos;

public sealed class DetalleModel(ApplicationDbContext db, CatalogService service) : CatalogPageModel
{
    public Team Team { get; private set; } = null!;
    public string OrganizationName { get; private set; } = "";
    public List<MemberRow> Members { get; private set; } = [];
    [BindProperty] public int Revision { get; set; }
    public async Task<IActionResult> OnGetAsync(long id) => await LoadAsync(id) ? Page() : NotFound();
    public async Task<IActionResult> OnPostBajaAsync(long id)
    {
        if (!ModelState.IsValid) return await LoadAsync(id) ? Page() : NotFound();
        var result = await service.DeactivateTeamAsync(User, id, Revision);
        if (result.Succeeded) { TempData["CatalogMessage"] = "Equipo dado de baja. Se conserva el historial."; return RedirectToPage(new { id }); }
        if (Report(result) is { } error) return error;
        return await LoadAsync(id) ? Page() : NotFound();
    }
    private async Task<bool> LoadAsync(long id)
    {
        var entity = await db.Teams.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return false;
        Team = entity; Revision = entity.Revision;
        OrganizationName = await db.Organizations.Where(x => x.Id == entity.OrganizationId).Select(x => x.Name).SingleAsync();
        Members = await (from membership in db.TeamMemberships.AsNoTracking()
            join employee in db.Employees on membership.EmployeeId equals employee.Id
            where membership.TeamId == id
            orderby membership.IsActive descending, employee.DisplayName
            select new MemberRow(employee.Code, employee.DisplayName, membership.IsActive, employee.IsActive)).ToListAsync();
        return true;
    }
    public sealed record MemberRow(string Code, string Name, bool ActiveMembership, bool ActiveEmployee);
}
