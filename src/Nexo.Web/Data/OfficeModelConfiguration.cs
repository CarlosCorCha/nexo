using Microsoft.EntityFrameworkCore;
using Nexo.Web.Domain;

namespace Nexo.Web.Data;

public static class OfficeModelConfiguration
{
    public static void Configure(ModelBuilder model)
    {
        var org = model.Entity<Organization>();
        org.ToTable("Organizations", t => t.HasCheckConstraint("CK_Organization_Name", "length(trim(Name)) BETWEEN 1 AND 160"));
        org.Property(x => x.Name).HasMaxLength(160).IsRequired();
        org.HasIndex(x => x.IsActive).IsUnique().HasFilter("IsActive = 1");
        Revision<Organization>(model);

        var site = model.Entity<Site>();
        site.ToTable("Sites");
        site.Property(x => x.Code).HasMaxLength(24).IsRequired();
        site.Property(x => x.Name).HasMaxLength(120).IsRequired();
        site.Property(x => x.TimeZoneId).HasMaxLength(80).IsRequired();
        site.HasIndex(x => new { x.OrganizationId, x.Code }).IsUnique();
        site.HasOne<Organization>().WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);

        var floor = model.Entity<Floor>();
        floor.ToTable("Floors");
        floor.Property(x => x.Code).HasMaxLength(24).IsRequired();
        floor.Property(x => x.Name).HasMaxLength(120).IsRequired();
        floor.HasIndex(x => new { x.SiteId, x.Code }).IsUnique();
        floor.HasOne<Site>().WithMany().HasForeignKey(x => x.SiteId).OnDelete(DeleteBehavior.Restrict);

        var zone = model.Entity<Zone>();
        zone.ToTable("Zones");
        zone.Property(x => x.Code).HasMaxLength(24).IsRequired();
        zone.Property(x => x.Name).HasMaxLength(120).IsRequired();
        zone.HasIndex(x => new { x.FloorId, x.Code }).IsUnique();
        zone.HasOne<Floor>().WithMany().HasForeignKey(x => x.FloorId).OnDelete(DeleteBehavior.Restrict);

        var department = model.Entity<Department>();
        department.ToTable("Departments");
        department.Property(x => x.Code).HasMaxLength(24).IsRequired();
        department.Property(x => x.Name).HasMaxLength(120).IsRequired();
        department.HasIndex(x => new { x.OrganizationId, x.Code }).IsUnique();
        department.HasOne<Organization>().WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);

        var employee = model.Entity<Employee>();
        employee.ToTable("Employees", t =>
        {
            t.HasCheckConstraint("CK_Employee_Code", "length(trim(Code)) BETWEEN 1 AND 24 AND Code = upper(Code)");
            t.HasCheckConstraint("CK_Employee_Name", "length(trim(DisplayName)) BETWEEN 1 AND 120");
        });
        employee.Property(x => x.Code).HasMaxLength(24).IsRequired();
        employee.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
        employee.Property(x => x.Email).HasMaxLength(160).IsRequired();
        employee.HasIndex(x => new { x.OrganizationId, x.Code }).IsUnique();
        employee.HasIndex(x => x.UserAccountId).IsUnique().HasFilter("UserAccountId IS NOT NULL");
        employee.HasOne<Organization>().WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        employee.HasOne<Department>().WithMany().HasForeignKey(x => x.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        employee.HasOne<NexoUser>().WithMany().HasForeignKey(x => x.UserAccountId).OnDelete(DeleteBehavior.Restrict);
        Revision<Employee>(model);

        var team = model.Entity<Team>();
        team.ToTable("Teams");
        team.Property(x => x.Code).HasMaxLength(24).IsRequired();
        team.Property(x => x.Name).HasMaxLength(120).IsRequired();
        team.HasIndex(x => new { x.OrganizationId, x.Code }).IsUnique();
        team.HasOne<Organization>().WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        Revision<Team>(model);

        var membership = model.Entity<TeamMembership>();
        membership.ToTable("TeamMemberships");
        membership.HasIndex(x => new { x.TeamId, x.EmployeeId }).IsUnique();
        membership.HasOne<Team>().WithMany().HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Restrict);
        membership.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        var desk = model.Entity<Desk>();
        desk.ToTable("Desks");
        desk.Property(x => x.Code).HasMaxLength(24).IsRequired();
        desk.Property(x => x.PositionKey).HasMaxLength(40).IsRequired();
        desk.HasIndex(x => x.Code).IsUnique();
        desk.HasIndex(x => x.PositionKey).IsUnique();
        desk.HasAlternateKey(x => new { x.Id, x.ZoneId });
        desk.HasOne<Zone>().WithMany().HasForeignKey(x => x.ZoneId).OnDelete(DeleteBehavior.Restrict);
        Revision<Desk>(model);

        var request = model.Entity<ReservationRequest>();
        request.ToTable("ReservationRequests", t =>
        {
            t.HasCheckConstraint("CK_Request_Status", "Status IN (1, 2, 3, 4, 5)");
            t.HasCheckConstraint("CK_Request_Desk", "(Status = 3 AND DeskId IS NULL) OR (Status IN (1, 2) AND DeskId IS NOT NULL) OR Status IN (4, 5)");
        });
        request.HasIndex(x => new { x.EmployeeId, x.Day }).IsUnique().HasFilter("Status IN (1, 2, 3)");
        request.HasIndex(x => new { x.DeskId, x.Day }).IsUnique().HasFilter("DeskId IS NOT NULL AND Status IN (1, 2)");
        request.HasIndex(x => new { x.ZoneId, x.Day, x.Status, x.CreatedUtc, x.Id });
        request.HasOne<Employee>().WithMany().HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        request.HasOne<Zone>().WithMany().HasForeignKey(x => x.ZoneId).OnDelete(DeleteBehavior.Restrict);
        request.HasOne<Desk>().WithMany().HasForeignKey(x => new { x.DeskId, x.ZoneId }).HasPrincipalKey(x => new { x.Id, x.ZoneId }).OnDelete(DeleteBehavior.Restrict);
        Revision<ReservationRequest>(model);

        var history = model.Entity<ReservationEvent>();
        history.ToTable("ReservationEvents");
        history.Property(x => x.OperationKey).HasMaxLength(80).IsRequired();
        history.Property(x => x.Kind).HasMaxLength(40).IsRequired();
        history.HasIndex(x => new { x.RequestId, x.OperationKey }).IsUnique();
        history.HasOne<ReservationRequest>().WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Restrict);
        history.HasOne<NexoUser>().WithMany().HasForeignKey(x => x.ActorUserId).OnDelete(DeleteBehavior.Restrict);

        var notice = model.Entity<InternalNotice>();
        notice.ToTable("InternalNotices");
        notice.Property(x => x.Kind).HasMaxLength(40).IsRequired();
        notice.Property(x => x.Message).HasMaxLength(500).IsRequired();
        notice.HasIndex(x => new { x.RequestId, x.RecipientUserId, x.Kind }).IsUnique();
        notice.HasOne<ReservationRequest>().WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Restrict);
        notice.HasOne<NexoUser>().WithMany().HasForeignKey(x => x.RecipientUserId).OnDelete(DeleteBehavior.Restrict);

        model.Entity<ApplicationParameters>().ToTable("ApplicationParameters", t =>
        {
            t.HasCheckConstraint("CK_Parameters_Singleton", "Id = 1");
            t.HasCheckConstraint("CK_Parameters_Window", "DayStartMinutes BETWEEN 0 AND 1439 AND DayEndMinutes BETWEEN 1 AND 1440 AND DayEndMinutes > DayStartMinutes AND EarlyConfirmationMinutes >= 0 AND ConfirmationGraceMinutes > 0");
        });
    }

    private static void Revision<T>(ModelBuilder model) where T : class, IRevisioned =>
        model.Entity<T>().Property(x => x.Revision).IsConcurrencyToken();
}
