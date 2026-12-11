using Microsoft.EntityFrameworkCore;
using Nexo.Web.Domain;

namespace Nexo.Web.Data;

/// <summary>Datos ficticios de primera ejecución; no ejecuta el circuito de reservas.</summary>
public static class OfficeDemoData
{
    public static async Task InitializeAsync(ApplicationDbContext db, DateTime utcNow, DateOnly? referenceDay = null)
    {
        // El marcador persiste: un arranque normal nunca desplaza fechas ni recupera bajas.
        if (await db.Parameters.AnyAsync()) return;
        if (await db.Organizations.AnyAsync())
            throw new InvalidOperationException("Existen datos de oficina sin marcador de inicialización. No se sobrescriben automáticamente.");
        if (utcNow.Kind != DateTimeKind.Utc) throw new ArgumentException("Se necesita un instante UTC.", nameof(utcNow));
        var localDay = referenceDay ?? DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(utcNow, TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid")));
        var org = new Organization { Name = "Nexo Oficina de demostración" };
        db.Organizations.Add(org);
        await db.SaveChangesAsync();
        var site = new Site { OrganizationId = org.Id, Code = "SEV", Name = "Oficina de Sevilla" };
        var department = new Department { OrganizationId = org.Id, Code = "DES", Name = "Desarrollo" };
        var team = new Team { OrganizationId = org.Id, Code = "NEXO", Name = "Equipo Nexo" };
        db.AddRange(site, department, team);
        await db.SaveChangesAsync();
        var floor = new Floor { SiteId = site.Id, Code = "P0", Name = "Planta principal" };
        db.Floors.Add(floor);
        await db.SaveChangesAsync();
        // Cuatro zonas y dieciséis puestos, como exige ET05. Solo primera ejecución o restablecimiento explícito.
        var zones = new[] { ("FOCO", "Concentración"), ("EQUIPO", "Encuentro de equipo"), ("VENTANA", "Junto a la ventana"), ("FLEX", "Espacio flexible") }
            .Select(x => new Zone { FloorId = floor.Id, Code = x.Item1, Name = x.Item2 }).ToArray();
        db.Zones.AddRange(zones);
        await db.SaveChangesAsync();
        var users = await db.Users.Where(x => x.UserName == "carlos" || x.UserName == "ana").ToDictionaryAsync(x => x.UserName!);
        var employees = Enumerable.Range(1, 19).Select(n => new Employee
        {
            OrganizationId = org.Id, DepartmentId = department.Id, Code = $"EMP{n:000}",
            DisplayName = n switch { 1 => "Carlos", 2 => "Ana", _ => $"Persona de demostración {n:00}" },
            Email = n switch { 1 => "carlos@nexo.local", 2 => "ana@nexo.local", _ => $"persona{n:00}@nexo.local" },
            UserAccountId = n switch { 1 => users.GetValueOrDefault("carlos")?.Id, 2 => users.GetValueOrDefault("ana")?.Id, _ => null }
        }).ToArray();
        var desks = Enumerable.Range(1, 16).Select(n => new Desk { ZoneId = zones[(n - 1) / 4].Id, Code = $"P{n:00}", PositionKey = $"puesto-{n:00}" }).ToArray();
        db.Employees.AddRange(employees);
        db.Desks.AddRange(desks);
        await db.SaveChangesAsync();
        db.TeamMemberships.AddRange(employees.Take(2).Select(e => new TeamMembership { EmployeeId = e.Id, TeamId = team.Id }));
        // Jornada de equipo: Carlos en P06, Ana en P08, P07 libre.
        db.ReservationRequests.Add(Request(employees[0], desks[5], localDay.AddDays(1), RequestStatus.Pending));
        db.ReservationRequests.Add(Request(employees[1], desks[7], localDay.AddDays(1), RequestStatus.Confirmed));
        // Otra jornada completamente ocupada, con una persona en espera.
        for (var n = 0; n < 16; n++) db.ReservationRequests.Add(Request(employees[n], desks[n], localDay.AddDays(2), RequestStatus.Confirmed));
        db.ReservationRequests.Add(Request(employees[16], null, localDay.AddDays(2), RequestStatus.Waiting));
        var expiredPending = Request(employees[17], desks[15], localDay, RequestStatus.Pending);
        expiredPending.ExpiresUtc = utcNow.AddMinutes(-5);
        db.ReservationRequests.Add(expiredPending);
        // La persona 19 no tiene solicitudes: control para la futura prueba de baja sin dependencias.
        db.Parameters.Add(new ApplicationParameters { DemoReferenceDate = localDay, DemoInitializedUtc = utcNow });
        await db.SaveChangesAsync();

        ReservationRequest Request(Employee employee, Desk? desk, DateOnly day, RequestStatus status) => new()
        {
            EmployeeId = employee.Id, ZoneId = desk?.ZoneId ?? zones[0].Id, DeskId = desk?.Id, Day = day, Status = status,
            CreatedUtc = utcNow.AddMinutes(-30), AssignedUtc = desk is null ? null : utcNow.AddMinutes(-30),
            ExpiresUtc = status == RequestStatus.Pending ? AtLocal(day, 9, 15) : null
        };
    }

    private static DateTime AtLocal(DateOnly day, int hour, int minute) =>
        TimeZoneInfo.ConvertTimeToUtc(day.ToDateTime(new TimeOnly(hour, minute), DateTimeKind.Unspecified),
            TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid"));
}
