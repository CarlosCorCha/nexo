using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Nexo.Testing;
using Nexo.Web.Data;
using Nexo.Web.Domain;

namespace Nexo.Web.Tests;

[Trait("Category", "Integration")]
public sealed class OfficeDomainTests : IAsyncLifetime
{
    private readonly string directory = Path.Combine(Path.GetTempPath(), "nexo-office-" + Guid.NewGuid().ToString("N"));
    private NexoFactory factory = null!;
    public Task InitializeAsync() { factory = new NexoFactory(directory); _ = factory.Services; return Task.CompletedTask; }
    public async Task DisposeAsync()
    {
        await factory.DisposeAsync();
        SqliteConnection.ClearAllPools();
        Assert.StartsWith(Path.GetFullPath(Path.GetTempPath()), Path.GetFullPath(directory), StringComparison.OrdinalIgnoreCase);
        if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
    }

    [Fact]
    public async Task Initial_seed_has_two_accounts_nineteen_employees_and_independent_scenarios()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Equal(2, await db.Users.CountAsync());
        Assert.Equal(19, await db.Employees.CountAsync());
        Assert.Equal(16, await db.Desks.CountAsync());
        Assert.Equal(4, await db.Zones.CountAsync());
        Assert.Equal(new[] { 4, 4, 4, 4 }, await db.Desks.GroupBy(x => x.ZoneId).OrderBy(x => x.Key).Select(x => x.Count()).ToArrayAsync());
        Assert.Equal(20, await db.ReservationRequests.CountAsync());
        Assert.Equal(2, await db.TeamMemberships.CountAsync());
        var parameters = await db.Parameters.SingleAsync();
        var requests = await db.ReservationRequests.ToArrayAsync();
        var carlos = await db.Employees.SingleAsync(x => x.DisplayName == "Carlos");
        var desk = await db.Desks.SingleAsync(x => x.Code == "P06");
        Assert.Contains(requests, x => x.EmployeeId == carlos.Id && x.DeskId == desk.Id && x.Day == parameters.DemoReferenceDate.AddDays(1));
        Assert.Equal(16, requests.Count(x => x.Day == parameters.DemoReferenceDate.AddDays(2) && x.DeskId != null));
        Assert.Single(requests, x => x.Status == RequestStatus.Waiting && x.DeskId == null);
        Assert.Contains(requests, x => x.Status == RequestStatus.Pending && x.ExpiresUtc < parameters.DemoInitializedUtc);
    }

    [Fact]
    public async Task A_normal_restart_keeps_dates_changes_and_logical_deletions()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var parameters = await db.Parameters.AsNoTracking().SingleAsync();
        var before = await db.ReservationRequests.AsNoTracking().OrderBy(x => x.Id).Select(x => new { x.Id, x.Day, x.Status }).ToArrayAsync();
        var employee = await db.Employees.SingleAsync(x => x.Code == "EMP019");
        employee.IsActive = false;
        var organization = await db.Organizations.SingleAsync();
        organization.Name = "Nombre modificado";
        await db.SaveChangesAsync();
        await OfficeDemoData.InitializeAsync(db, parameters.DemoInitializedUtc.AddDays(20));
        db.ChangeTracker.Clear();
        Assert.Equal(parameters.DemoReferenceDate, (await db.Parameters.SingleAsync()).DemoReferenceDate);
        Assert.Equal(before, await db.ReservationRequests.OrderBy(x => x.Id).Select(x => new { x.Id, x.Day, x.Status }).ToArrayAsync());
        Assert.False((await db.Employees.SingleAsync(x => x.Id == employee.Id)).IsActive);
        Assert.Equal("Nombre modificado", (await db.Organizations.SingleAsync()).Name);
    }

    [Fact]
    public async Task SQLite_rejects_two_active_organizations()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Organizations.Add(new Organization { Name = "Segunda organización" });
        await AssertConstraintAsync(db, 2067);
    }

    [Fact]
    public async Task Employee_codes_are_trimmed_and_normalized_before_uniqueness_is_checked()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        db.Employees.Add(new Employee { OrganizationId = (await db.Organizations.SingleAsync()).Id, Code = " emp001 ", DisplayName = "Duplicado", Email = "otro@nexo.local" });
        await AssertConstraintAsync(db, 2067);
    }

    [Fact]
    public async Task Creating_an_employee_does_not_create_an_identity_account()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var employee = new Employee { OrganizationId = (await db.Organizations.SingleAsync()).Id, Code = " emp020 ", DisplayName = "Otra persona", Email = "otra@nexo.local" };
        db.Employees.Add(employee);
        await db.SaveChangesAsync();
        Assert.Equal("EMP020", employee.Code);
        Assert.Null(employee.UserAccountId);
        Assert.Equal(2, await db.Users.CountAsync());
    }

    [Fact]
    public async Task SQLite_rejects_two_active_requests_for_one_employee_on_one_day()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var original = await db.ReservationRequests.FirstAsync(x => x.Status == RequestStatus.Pending && x.Day > DateOnly.MinValue);
        var free = await db.Desks.SingleAsync(x => x.Code == "P07");
        db.ReservationRequests.Add(new ReservationRequest { EmployeeId = original.EmployeeId, ZoneId = original.ZoneId, DeskId = free.Id, Day = original.Day, Status = RequestStatus.Pending, CreatedUtc = DateTime.UtcNow });
        await AssertConstraintAsync(db, 2067);
    }

    [Fact]
    public async Task SQLite_rejects_two_active_assignments_to_one_desk_on_one_day()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var original = await db.ReservationRequests.FirstAsync(x => x.Status == RequestStatus.Confirmed);
        var control = await db.Employees.SingleAsync(x => x.Code == "EMP019");
        db.ReservationRequests.Add(new ReservationRequest { EmployeeId = control.Id, ZoneId = original.ZoneId, DeskId = original.DeskId, Day = original.Day, Status = RequestStatus.Confirmed, CreatedUtc = DateTime.UtcNow });
        await AssertConstraintAsync(db, 2067);
    }

    [Fact]
    public async Task A_waiting_request_cannot_occupy_a_desk()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var desk = await db.Desks.FirstAsync();
        db.ReservationRequests.Add(new ReservationRequest { EmployeeId = (await db.Employees.SingleAsync(x => x.Code == "EMP019")).Id, ZoneId = desk.ZoneId, DeskId = desk.Id, Day = new DateOnly(2035, 1, 1), Status = RequestStatus.Waiting, CreatedUtc = DateTime.UtcNow });
        await AssertConstraintAsync(db, 275);
    }

    [Fact]
    public async Task A_desk_cannot_be_assigned_through_another_zone()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var desk = await db.Desks.FirstAsync();
        var otherZone = new Zone { FloorId = (await db.Floors.FirstAsync()).Id, Code = "OTRA", Name = "Otra zona" };
        db.Zones.Add(otherZone);await db.SaveChangesAsync();
        db.ReservationRequests.Add(new ReservationRequest { EmployeeId = (await db.Employees.SingleAsync(x => x.Code == "EMP019")).Id, ZoneId = otherZone.Id, DeskId = desk.Id, Day = new DateOnly(2035, 1, 1), Status = RequestStatus.Pending, CreatedUtc = DateTime.UtcNow });
        await AssertConstraintAsync(db, 787);
    }

    [Fact]
    public async Task A_cancelled_historical_request_does_not_block_a_new_active_request()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var original = await db.ReservationRequests.FirstAsync(x => x.Status == RequestStatus.Pending);
        original.Status = RequestStatus.Cancelled;await db.SaveChangesAsync();
        db.ReservationRequests.Add(new ReservationRequest { EmployeeId = original.EmployeeId, ZoneId = original.ZoneId, DeskId = original.DeskId, Day = original.Day, Status = RequestStatus.Pending, CreatedUtc = DateTime.UtcNow });
        await db.SaveChangesAsync();
        Assert.Equal(2, await db.ReservationRequests.CountAsync(x => x.EmployeeId == original.EmployeeId && x.Day == original.Day));
    }

    [Fact]
    public async Task Concurrent_catalog_changes_reject_a_stale_revision()
    {
        using var scope1 = factory.Services.CreateScope();using var scope2 = factory.Services.CreateScope();
        var db1 = scope1.ServiceProvider.GetRequiredService<ApplicationDbContext>();var db2 = scope2.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var first = await db1.Organizations.SingleAsync();var second = await db2.Organizations.SingleAsync();
        first.Name = "Primera modificación";await db1.SaveChangesAsync();
        second.Name = "Edición obsoleta";
        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => db2.SaveChangesAsync());
        Assert.Equal(2, first.Revision);
    }

    [Fact]
    public async Task Migration_upgrades_the_original_access_schema_without_replacing_accounts()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(new SqliteConnectionStringBuilder { DataSource = Path.Combine(directory, "upgrade.db"), ForeignKeys = true }.ToString()).Options;
        await using var db = new ApplicationDbContext(options);
        await db.GetService<IMigrator>().MigrateAsync("20261125202325_InitialAccess");
        var lastAccess = new DateTime(2026, 11, 30, 17, 0, 0, DateTimeKind.Utc);
        db.Users.Add(new NexoUser { Id = "legacy-id", UserName = "legacy", NormalizedUserName = "LEGACY", DisplayName = "Cuenta anterior", PasswordHash = "hash-historico", LastAccessUtc = lastAccess });
        await db.SaveChangesAsync();
        await db.Database.MigrateAsync();db.ChangeTracker.Clear();
        var account = await db.Users.SingleAsync();
        Assert.Equal("legacy-id", account.Id);Assert.Equal("hash-historico", account.PasswordHash);Assert.Equal(lastAccess, account.LastAccessUtc);
        Assert.Empty(await db.Organizations.ToArrayAsync());
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task Foreign_keys_preserve_referenced_history()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var employee = await db.Employees.SingleAsync(x => x.Code == "EMP001");
        db.Employees.Remove(employee);
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        var sqlite = Assert.IsType<SqliteException>(exception.InnerException);
        Assert.Equal(19, sqlite.SqliteErrorCode);
        Assert.Contains("FOREIGN KEY", sqlite.Message, StringComparison.OrdinalIgnoreCase);
        db.ChangeTracker.Clear();
        Assert.True(await db.Employees.AnyAsync(x => x.Id == employee.Id));
        Assert.True(await db.ReservationRequests.AnyAsync(x => x.EmployeeId == employee.Id));
    }

    private static async Task AssertConstraintAsync(ApplicationDbContext db, int extendedCode)
    {
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
        var sqlite = Assert.IsType<SqliteException>(exception.InnerException);
        Assert.Equal(19, sqlite.SqliteErrorCode);Assert.Equal(extendedCode, sqlite.SqliteExtendedErrorCode);
    }
}
