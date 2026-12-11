using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Data;
using Nexo.Web.Domain;

namespace Nexo.Web.Services;

/// <summary>Reglas de organización, empleados y equipos. No crea cuentas ni modifica reservas o pertenencias.</summary>
public sealed class CatalogService(ApplicationDbContext db)
{
    public Task<CatalogResult> SaveOrganizationAsync(ClaimsPrincipal actor, long? id, OrganizationInput input) => WriteAsync(actor, async () =>
    {
        input.Name = input.Name?.Trim() ?? "";
        if (Validate(input) is { } invalid) return invalid;
        var entity = id is null ? new Organization() : await db.Organizations.SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return CatalogResult.NotFound();
        if (id is not null && entity.Revision != input.Revision) return CatalogResult.Stale();
        if (!entity.IsActive) return CatalogResult.Invalid("La organización está de baja; conserva sus datos para consulta.");
        if (await db.Organizations.AnyAsync(x => x.IsActive && x.Id != (id ?? 0)))
            return CatalogResult.Invalid("Ya existe una organización activa. No se ha creado otra.");
        entity.Name = input.Name;
        if (id is null) db.Organizations.Add(entity);
        await db.SaveChangesAsync();
        return CatalogResult.Success(entity.Id);
    });

    public Task<CatalogResult> DeactivateOrganizationAsync(ClaimsPrincipal actor, long id, int revision) => WriteAsync(actor, async () =>
    {
        var entity = await db.Organizations.SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return CatalogResult.NotFound();
        if (entity.Revision != revision) return CatalogResult.Stale();
        if (await db.Sites.AnyAsync(x => x.OrganizationId == id && x.IsActive)
            || await db.Employees.AnyAsync(x => x.OrganizationId == id && x.IsActive)
            || await db.Teams.AnyAsync(x => x.OrganizationId == id && x.IsActive)
            || await db.Departments.AnyAsync(x => x.OrganizationId == id && x.IsActive))
            return CatalogResult.Invalid("No se puede dar de baja: la organización tiene sedes, departamentos, equipos o empleados activos.");
        entity.IsActive = false;
        await db.SaveChangesAsync();
        return CatalogResult.Success(entity.Id);
    });

    public Task<CatalogResult> SaveEmployeeAsync(ClaimsPrincipal actor, long? id, EmployeeInput input) => WriteAsync(actor, async () =>
    {
        input.Code = input.Code?.Trim().ToUpperInvariant() ?? "";
        input.DisplayName = input.DisplayName?.Trim() ?? "";
        input.Email = input.Email?.Trim() ?? "";
        if (Validate(input) is { } invalid) return invalid;
        var entity = id is null ? new Employee() : await db.Employees.SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return CatalogResult.NotFound();
        if (id is not null && entity.Revision != input.Revision) return CatalogResult.Stale();
        if (!entity.IsActive) return CatalogResult.Invalid("El empleado está de baja; conserva sus datos para consulta.");
        if (id is not null && entity.OrganizationId != input.OrganizationId)
            return CatalogResult.Invalid("No se puede cambiar la organización de un empleado existente.", nameof(input.OrganizationId));
        if (!await db.Organizations.AnyAsync(x => x.Id == input.OrganizationId && x.IsActive))
            return CatalogResult.Invalid("Selecciona una organización activa.", nameof(input.OrganizationId));
        if (input.DepartmentId is { } department && !await db.Departments.AnyAsync(x => x.Id == department && x.OrganizationId == input.OrganizationId && x.IsActive))
            return CatalogResult.Invalid("El departamento debe estar activo y pertenecer a la organización.", nameof(input.DepartmentId));
        if (await db.Employees.AnyAsync(x => x.OrganizationId == input.OrganizationId && x.Code == input.Code && x.Id != (id ?? 0)))
            return CatalogResult.Invalid("Ese código ya pertenece a un empleado, incluso si está de baja.", nameof(input.Code));
        entity.OrganizationId = input.OrganizationId;
        entity.DepartmentId = input.DepartmentId;
        entity.Code = input.Code;
        entity.DisplayName = input.DisplayName;
        entity.Email = input.Email;
        // UserAccountId e IsActive no proceden del formulario: evita asignaciones y reactivaciones implícitas.
        if (id is null) db.Employees.Add(entity);
        await db.SaveChangesAsync();
        return CatalogResult.Success(entity.Id);
    });

    public Task<CatalogResult> DeactivateEmployeeAsync(ClaimsPrincipal actor, long id, int revision) => WriteAsync(actor, async () =>
    {
        var entity = await db.Employees.SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return CatalogResult.NotFound();
        if (entity.Revision != revision) return CatalogResult.Stale();
        if (await db.ReservationRequests.AnyAsync(x => x.EmployeeId == id && (x.Status == RequestStatus.Pending || x.Status == RequestStatus.Confirmed || x.Status == RequestStatus.Waiting))
            || await db.TeamMemberships.AnyAsync(x => x.EmployeeId == id && x.IsActive))
            return CatalogResult.Invalid("No se puede dar de baja: el empleado tiene solicitudes o pertenencias a equipos activas.");
        entity.IsActive = false;
        await db.SaveChangesAsync();
        return CatalogResult.Success(entity.Id);
    });

    public Task<CatalogResult> SaveTeamAsync(ClaimsPrincipal actor, long? id, TeamInput input) => WriteAsync(actor, async () =>
    {
        input.Code = input.Code?.Trim().ToUpperInvariant() ?? "";
        input.Name = input.Name?.Trim() ?? "";
        if (Validate(input) is { } invalid) return invalid;
        var entity = id is null ? new Team() : await db.Teams.SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return CatalogResult.NotFound();
        if (id is not null && entity.Revision != input.Revision) return CatalogResult.Stale();
        if (!entity.IsActive) return CatalogResult.Invalid("El equipo está de baja; conserva sus datos para consulta.");
        if (id is not null && entity.OrganizationId != input.OrganizationId)
            return CatalogResult.Invalid("No se puede cambiar la organización de un equipo existente.", nameof(input.OrganizationId));
        if (!await db.Organizations.AnyAsync(x => x.Id == input.OrganizationId && x.IsActive))
            return CatalogResult.Invalid("Selecciona una organización activa.", nameof(input.OrganizationId));
        if (await db.Teams.AnyAsync(x => x.OrganizationId == input.OrganizationId && x.Code == input.Code && x.Id != (id ?? 0)))
            return CatalogResult.Invalid("Ese código ya pertenece a un equipo, incluso si está de baja.", nameof(input.Code));
        entity.OrganizationId = input.OrganizationId;
        entity.Code = input.Code;
        entity.Name = input.Name;
        if (id is null) db.Teams.Add(entity);
        await db.SaveChangesAsync();
        return CatalogResult.Success(entity.Id);
    });

    public Task<CatalogResult> DeactivateTeamAsync(ClaimsPrincipal actor, long id, int revision) => WriteAsync(actor, async () =>
    {
        var entity = await db.Teams.SingleOrDefaultAsync(x => x.Id == id);
        if (entity is null) return CatalogResult.NotFound();
        if (entity.Revision != revision) return CatalogResult.Stale();
        if (await db.TeamMemberships.AnyAsync(x => x.TeamId == id && x.IsActive))
            return CatalogResult.Invalid("No se puede dar de baja: el equipo tiene pertenencias activas.");
        entity.IsActive = false;
        await db.SaveChangesAsync();
        return CatalogResult.Success(entity.Id);
    });

    private static CatalogResult? Validate(object input)
    {
        var errors = new List<ValidationResult>();
        return Validator.TryValidateObject(input, new ValidationContext(input), errors, true) ? null
            : new(null, errors.SelectMany(e => e.MemberNames.DefaultIfEmpty("").Select(field => new CatalogError(field, e.ErrorMessage!))).ToArray());
    }

    private async Task<CatalogResult> WriteAsync(ClaimsPrincipal actor, Func<Task<CatalogResult>> action)
    {
        if (!actor.IsInRole(DemoAccounts.AdministratorRole)) throw new UnauthorizedAccessException("Se necesita el perfil de administración.");
        try
        {
            // SQLite inicia una transacción de escritura: las consultas de dependencia y la modificación son atómicas.
            await using var transaction = await db.Database.BeginTransactionAsync();
            var result = await action();
            if (result.Succeeded) await transaction.CommitAsync();
            return result;
        }
        catch (DbUpdateConcurrencyException) { db.ChangeTracker.Clear(); return CatalogResult.Stale(); }
        catch (DbUpdateException e) when (e.InnerException is SqliteException { SqliteErrorCode: 19 })
        {
            db.ChangeTracker.Clear();
            return new(null, [new("", "Los datos entran en conflicto con otro registro. Recarga y comprueba el identificador y las relaciones.")], Conflict: true);
        }
        catch (SqliteException e) when (e.SqliteErrorCode is 5 or 6)
        {
            db.ChangeTracker.Clear();
            return new(null, [new("", "Otra operación está utilizando los datos. Vuelve a abrir el registro e inténtalo de nuevo.")], Conflict: true);
        }
    }
}
