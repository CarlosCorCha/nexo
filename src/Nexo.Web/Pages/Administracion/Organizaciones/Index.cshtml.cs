using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Domain;

namespace Nexo.Web.Pages.Administracion.Organizaciones;

public sealed class IndexModel(ApplicationDbContext db) : CatalogPageModel
{
    public List<Organization> Organizations { get; private set; } = [];
    public async Task OnGetAsync() => Organizations = await db.Organizations.AsNoTracking().OrderByDescending(x => x.IsActive).ThenBy(x => x.Name).ToListAsync();
}
