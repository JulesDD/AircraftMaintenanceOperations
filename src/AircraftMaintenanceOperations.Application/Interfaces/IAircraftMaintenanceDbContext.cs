namespace AircraftMaintenanceOperations.Application.Interfaces;

public interface IAircraftMaintenanceDbContext
{
    DbSet<Aircraft> Aircrafts { get; }
    DbSet<AircraftBranchHistory> AircraftBranchHistories { get; }
    DbSet<Branch> Branches { get; }
    DbSet<InventoryPart> InventoryParts { get; }
    DbSet<InventoryUsage> InventoryUsages { get; }
    DbSet<InventoryIssue> InventoryIssues { get; }
    DbSet<InventoryTransaction> InventoryTransactions { get; }
    DbSet<InventoryStock> InventoryStocks { get; }
    DbSet<InventoryLocation> InventoryLocations { get; }
    DbSet<InventorySerialNumber> InventorySerialNumbers { get; }
    DbSet<InventorySerialNumberHistory> InventorySerialNumberHistories { get; }
    DbSet<InventoryLot> InventoryLots { get; }
    DbSet<InventoryLotStock> InventoryLotStocks { get; }
    DbSet<MaintenanceRequestCounter> MaintenanceRequestCounters { get; }
    DbSet<MaintenanceRequest> MaintenanceRequests { get; }
    DbSet<Organization> Organizations { get; }
    DbSet<Pilot> Pilots { get; }
    DbSet<Technician> Technicians { get; }
    DbSet<User> Users { get; }
    DbSet <UserBranchAuthorization> UserBranchAuthorizations { get; }
    DbSet<WorkOrderCounter> WorkOrderCounters { get; }
    DbSet<WorkOrder> WorkOrders { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
