using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Domain;

namespace Nexo.Web.Services;

public enum DemoScenario { Complete = 1, OrganizationOnly = 2 }

/// <summary>Restablecimiento explícito de los datos ficticios. Nunca elimina cuentas ni recrea la base.</summary>
public sealed class DemoResetService(ApplicationDbContext db)
{
    public async Task<CatalogResult> ResetAsync(ClaimsPrincipal actor, DemoScenario scenario, DateOnly referenceDay, string confirmation, long expectedInitialization)
    {
        if (!actor.IsInRole(DemoAccounts.AdministratorRole)) throw new UnauthorizedAccessException("Se necesita el perfil de administración.");
        if (confirmation != "RESTABLECER") return CatalogResult.Invalid("Escribe RESTABLECER para confirmar la sustitución de los datos.", "Confirmation");
        if (!Enum.IsDefined(scenario) || referenceDay.Year is < 2000 or > 2100)
            return CatalogResult.Invalid("Selecciona un escenario y una fecha entre 2000 y 2100.");
        await using var transaction = await db.Database.BeginTransactionAsync();
        var parameters = await db.Parameters.AsNoTracking().SingleAsync();
        if (parameters.DemoInitializedUtc.Ticks != expectedInitialization) return CatalogResult.Stale();
        await db.InternalNotices.ExecuteDeleteAsync();
        await db.ReservationEvents.ExecuteDeleteAsync();
        await db.ReservationRequests.ExecuteDeleteAsync();
        await db.TeamMemberships.ExecuteDeleteAsync();
        await db.Desks.ExecuteDeleteAsync();
        await db.Employees.ExecuteDeleteAsync();
        await db.Teams.ExecuteDeleteAsync();
        await db.Departments.ExecuteDeleteAsync();
        await db.Zones.ExecuteDeleteAsync();
        await db.Floors.ExecuteDeleteAsync();
        await db.Sites.ExecuteDeleteAsync();
        await db.Organizations.ExecuteDeleteAsync();
        await db.Parameters.ExecuteDeleteAsync();
        db.ChangeTracker.Clear();
        var now = DateTime.UtcNow;
        if (scenario == DemoScenario.Complete) await OfficeDemoData.InitializeAsync(db, now, referenceDay);
        else
        {
            db.Organizations.Add(new Organization { Name = "Organización de prueba sin dependencias" });
            db.Parameters.Add(new ApplicationParameters { DemoReferenceDate = referenceDay, DemoInitializedUtc = now });
            await db.SaveChangesAsync();
        }
        await transaction.CommitAsync();
        return CatalogResult.Success(1);
    }
}
