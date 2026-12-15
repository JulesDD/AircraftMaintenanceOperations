using AircraftMaintenanceOperations.Domain.Common;

namespace AircraftMaintenanceOperations.Infrastructure.Persistence.Context;

public class AircraftMaintenanceDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>, IAircraftMaintenanceDbContext
{
    public AircraftMaintenanceDbContext(DbContextOptions<AircraftMaintenanceDbContext> options) : base(options)
    {
    }

    public DbSet<Aircraft> Aircrafts => Set<Aircraft>();
    public DbSet<AircraftBranchHistory> AircraftBranchHistories => Set<AircraftBranchHistory>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<InventoryPart> InventoryParts => Set<InventoryPart>();
    public DbSet<InventoryUsage> InventoryUsages => Set<InventoryUsage>();
    public DbSet<InventoryIssue> InventoryIssues => Set<InventoryIssue>();
    public DbSet<InventoryStock> InventoryStocks => Set<InventoryStock>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();
    public DbSet<InventoryLocation> InventoryLocations => Set<InventoryLocation>();
    public DbSet<InventorySerialNumber> InventorySerialNumbers => Set<InventorySerialNumber>();
    public DbSet<InventorySerialNumberHistory> InventorySerialNumberHistories => Set<InventorySerialNumberHistory>();
    public DbSet<InventoryLot> InventoryLots => Set<InventoryLot>();
    public DbSet<InventoryLotStock> InventoryLotStocks => Set<InventoryLotStock>();
    public DbSet<MaintenanceRequestCounter> MaintenanceRequestCounters => Set<MaintenanceRequestCounter>();
    public DbSet<MaintenanceRequest> MaintenanceRequests => Set<MaintenanceRequest>();
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Pilot> Pilots => Set<Pilot>();
    public DbSet<Technician> Technicians => Set<Technician>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserBranchAuthorization> UserBranchAuthorizations => Set<UserBranchAuthorization>();
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<WorkOrderCounter> WorkOrderCounters => Set<WorkOrderCounter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AircraftMaintenanceDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {

            if (entry.State == EntityState.Added) entry.Entity.SetCreatedDate(now);
            if (entry.State == EntityState.Modified) entry.Entity.SetModifiedDate(now);
        }

        return await base.SaveChangesAsync(cancellationToken);
    }
}
