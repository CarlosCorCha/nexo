using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Services;

namespace Nexo.Web.Pages.Administracion;

public sealed class DemostracionModel(ApplicationDbContext db, DemoResetService service) : CatalogPageModel
{
    [BindProperty] public ResetInput Input { get; set; } = new();
    public int Employees { get; private set; }
    public int Requests { get; private set; }
    public async Task OnGetAsync()
    {
        var parameters = await db.Parameters.AsNoTracking().SingleAsync();
        Input.ReferenceDay = parameters.DemoReferenceDate;
        Input.Initialization = parameters.DemoInitializedUtc.Ticks;
        await LoadCountsAsync();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) { await LoadCountsAsync(); return Page(); }
        var result = await service.ResetAsync(User, Input.Scenario, Input.ReferenceDay, Input.Confirmation, Input.Initialization);
        if (!result.Succeeded) { if (Report(result) is { } error) return error; await LoadCountsAsync(); return Page(); }
        TempData["CatalogMessage"] = "Datos de demostración restablecidos. Las cuentas se conservan; el arranque normal no repetirá esta operación.";
        return RedirectToPage();
    }
    private async Task LoadCountsAsync() { Employees = await db.Employees.CountAsync(); Requests = await db.ReservationRequests.CountAsync(); }
    public sealed class ResetInput
    {
        [Display(Name = "Escenario")] public DemoScenario Scenario { get; set; } = DemoScenario.Complete;
        [DataType(DataType.Date), Display(Name = "Día de referencia")] public DateOnly ReferenceDay { get; set; }
        [Required(ErrorMessage = "Escribe RESTABLECER para confirmar."), Display(Name = "Confirmación")]
        public string Confirmation { get; set; } = "";
        public long Initialization { get; set; }
    }
}
