using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;

namespace Nexo.Web.Pages.Administracion.Empleados;

public sealed class IndexModel(ApplicationDbContext db) : CatalogPageModel
{
    public List<EmployeeRow> Employees { get; private set; } = [];
    public async Task OnGetAsync() => Employees = await (
        from employee in db.Employees.AsNoTracking()
        join organization in db.Organizations on employee.OrganizationId equals organization.Id
        orderby employee.IsActive descending, employee.DisplayName
        select new EmployeeRow(employee.Id, employee.Code, employee.DisplayName, employee.Email, organization.Name, employee.IsActive)).ToListAsync();
    public sealed record EmployeeRow(long Id, string Code, string Name, string Email, string Organization, bool Active);
}
