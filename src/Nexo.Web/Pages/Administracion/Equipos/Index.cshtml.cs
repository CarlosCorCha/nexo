using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;

namespace Nexo.Web.Pages.Administracion.Equipos;

public sealed class IndexModel(ApplicationDbContext db) : CatalogPageModel
{
    public List<TeamRow> Teams { get; private set; } = [];
    public async Task OnGetAsync() => Teams = await (
        from team in db.Teams.AsNoTracking()
        join organization in db.Organizations on team.OrganizationId equals organization.Id
        orderby team.IsActive descending, team.Name
        select new TeamRow(team.Id, team.Code, team.Name, organization.Name, team.IsActive,
            db.TeamMemberships.Count(x => x.TeamId == team.Id && x.IsActive))).ToListAsync();
    public sealed record TeamRow(long Id, string Code, string Name, string Organization, bool Active, int ActiveMembers);
}
