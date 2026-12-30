namespace AircraftMaintenanceOperations.Domain.Entities;

public class MaterialRequestLine : BaseEntity
{
    public Guid InventoryPartId { get; set; }
    public InventoryPart InventoryPart { get; set; }
    public int RequestedQuantity { get; set; }
    public int ApprovedQuantity { get; set; }
    public int FulfilledQuantity { get; set; }
    public int OutstandingApprovalQuantity => RequestedQuantity - ApprovedQuantity;

    public int OutstandingFulfilmentQuantity => ApprovedQuantity - FulfilledQuantity;

    public static MaterialRequestLine Create(Guid inventoryPartId, int requestedQuantity)
    {
        if (inventoryPartId == Guid.Empty) throw new ArgumentException("Inventory part ID is required.", nameof(inventoryPartId));
        if (requestedQuantity <= 0) throw new ArgumentException("Requested quantity must be greater than zero.", nameof(requestedQuantity));
        return new MaterialRequestLine
        {
            InventoryPartId = inventoryPartId,
            RequestedQuantity = requestedQuantity,
            ApprovedQuantity = 0,
            FulfilledQuantity = 0
        };
    }
}
