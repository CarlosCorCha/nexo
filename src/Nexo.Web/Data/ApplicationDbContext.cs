using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Nexo.Web.Domain;

namespace Nexo.Web.Data;

public sealed class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<NexoUser>(options)
{
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Site> Sites => Set<Site>();
    public DbSet<Floor> Floors => Set<Floor>();
    public DbSet<Zone> Zones => Set<Zone>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<TeamMembership> TeamMemberships => Set<TeamMembership>();
    public DbSet<Desk> Desks => Set<Desk>();
    public DbSet<ReservationRequest> ReservationRequests => Set<ReservationRequest>();
    public DbSet<ReservationEvent> ReservationEvents => Set<ReservationEvent>();
    public DbSet<InternalNotice> InternalNotices => Set<InternalNotice>();
    public DbSet<ApplicationParameters> Parameters => Set<ApplicationParameters>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<NexoUser>().Property(x => x.DisplayName).HasMaxLength(100).IsRequired();
        OfficeModelConfiguration.Configure(builder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        PrepareChanges();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        PrepareChanges();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void PrepareChanges()
    {
        foreach (var entry in ChangeTracker.Entries<Employee>().Where(x => x.State is EntityState.Added or EntityState.Modified))
        {
            entry.Entity.Code = entry.Entity.Code.Trim().ToUpperInvariant();
        }
        foreach (var entry in ChangeTracker.Entries<Team>().Where(x => x.State is EntityState.Added or EntityState.Modified))
            entry.Entity.Code = entry.Entity.Code.Trim().ToUpperInvariant();
        foreach (var entry in ChangeTracker.Entries<IRevisioned>().Where(x => x.State == EntityState.Modified))
            entry.Entity.Revision = checked(entry.Property(x => x.Revision).OriginalValue + 1);
    }
}
