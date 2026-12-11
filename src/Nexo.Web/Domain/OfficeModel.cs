namespace Nexo.Web.Domain;

public interface IRevisioned { int Revision { get; set; } }

public sealed class Organization : IRevisioned
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public int Revision { get; set; } = 1;
}

public sealed class Site
{
    public long Id { get; set; }
    public long OrganizationId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string TimeZoneId { get; set; } = "Europe/Madrid";
    public bool IsActive { get; set; } = true;
}

public sealed class Floor
{
    public long Id { get; set; }
    public long SiteId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class Zone
{
    public long Id { get; set; }
    public long FloorId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class Department
{
    public long Id { get; set; }
    public long OrganizationId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class Employee : IRevisioned
{
    public long Id { get; set; }
    public long OrganizationId { get; set; }
    public long? DepartmentId { get; set; }
    public string Code { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Email { get; set; } = "";
    // Un empleado puede existir sin cuenta; su alta no crea credenciales.
    public string? UserAccountId { get; set; }
    public bool IsActive { get; set; } = true;
    public int Revision { get; set; } = 1;
}

public sealed class Team : IRevisioned
{
    public long Id { get; set; }
    public long OrganizationId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public int Revision { get; set; } = 1;
}

public sealed class TeamMembership
{
    public long Id { get; set; }
    public long TeamId { get; set; }
    public long EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class Desk : IRevisioned
{
    public long Id { get; set; }
    public long ZoneId { get; set; }
    public string Code { get; set; } = "";
    public string PositionKey { get; set; } = "";
    public bool IsEnabled { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public int Revision { get; set; } = 1;
}

public enum RequestStatus { Pending = 1, Confirmed = 2, Waiting = 3, Cancelled = 4, Expired = 5 }

public sealed class ReservationRequest : IRevisioned
{
    public long Id { get; set; }
    public long EmployeeId { get; set; }
    public long ZoneId { get; set; }
    public long? DeskId { get; set; }
    public DateOnly Day { get; set; }
    public RequestStatus Status { get; set; }
    public DateTime CreatedUtc { get; set; }
    public DateTime? AssignedUtc { get; set; }
    public DateTime? ExpiresUtc { get; set; }
    public int Revision { get; set; } = 1;
}

public sealed class ReservationEvent
{
    public long Id { get; set; }
    public long RequestId { get; set; }
    public string OperationKey { get; set; } = "";
    public string Kind { get; set; } = "";
    public DateTime OccurredUtc { get; set; }
    public string? ActorUserId { get; set; }
}

public sealed class InternalNotice
{
    public long Id { get; set; }
    public long RequestId { get; set; }
    public string RecipientUserId { get; set; } = "";
    public string Kind { get; set; } = "";
    public string Message { get; set; } = "";
    public DateTime CreatedUtc { get; set; }
    public bool IsRead { get; set; }
}

public sealed class ApplicationParameters
{
    public int Id { get; set; } = 1;
    public int DayStartMinutes { get; set; } = 9 * 60;
    public int DayEndMinutes { get; set; } = 18 * 60;
    public int EarlyConfirmationMinutes { get; set; } = 30;
    public int ConfirmationGraceMinutes { get; set; } = 15;
    public DateOnly DemoReferenceDate { get; set; }
    public DateTime DemoInitializedUtc { get; set; }
}
