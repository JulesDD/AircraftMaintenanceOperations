namespace AircraftMaintenanceOperations.Domain.Entities;

public class InventoryReturnLine : BaseEntity
{
    public Guid InventoryIssueId { get; set; }
    public InventoryIssue InventoryIssue { get; set; }
    public int ReturnedQuantity { get; set; }
    public string Remarks { get; set; } = string.Empty;

    public static InventoryReturn Create(Guid inventoryIssueId, int returnedQuantity)
    {
        if(inventoryIssueId == Guid.Empty) throw new ArgumentException("Inventory Issued Id is required", nameof(inventoryIssueId));
        if (returnedQuantity <= 0) throw new ArgumentException("Quantity must be greater than zero.", nameof(returnedQuantity));

        return new InventoryReturn
        {
            InventoryIssueId = inventoryIssueId,
            ReturnedQuantity = returnedQuantity
        };
    }
}
