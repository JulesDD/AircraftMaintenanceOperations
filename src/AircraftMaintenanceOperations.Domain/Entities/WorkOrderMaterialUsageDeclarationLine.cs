namespace AircraftMaintenanceOperations.Domain.Entities;

public class WorkOrderMaterialUsageDeclarationLine : BaseEntity
{
    public Guid InventoryIssueId { get; set; }
    public InventoryIssue InventoryIssue { get; set; }
    public int InstalledQuantity { get; set; }
    public int ConsumedQuantity { get; set; }
    public int ReturnedQuantity { get; set; }
    public int OutstandingQuantity => InstalledQuantity - ConsumedQuantity - ReturnedQuantity;
    public int unusedQuantity => InstalledQuantity - ConsumedQuantity;
    public string Remarks { get; set; } = string.Empty;

    public static WorkOrderMaterialUsageDeclarationLine Create(Guid inventoryIssueId, int installedQuantity)
    {
        if (inventoryIssueId == Guid.Empty) throw new ArgumentException("Inventory Issue Id is required.", nameof(inventoryIssueId));
        if (installedQuantity <= 0) throw new ArgumentNullException("Quantity must be greater than zero.", nameof(installedQuantity);

        return new WorkOrderMaterialUsageDeclarationLine
        {
            InventoryIssueId = inventoryIssueId,
            InstalledQuantity = installedQuantity,
            ConsumedQuantity = 0,
            ReturnedQuantity = 0
        };
    }
}
