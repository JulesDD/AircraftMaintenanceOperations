namespace AircraftMaintenanceOperations.Domain.Entities;

public class PurchaseRequisitionLine : BaseEntity
{
    public Guid InventoryPartId { get; set; }
    public InventoryPart InventoryPart { get; set; }
    public MaterialRequestLine MaterialRequestLine { get; set; }
    public int RequestedQuantity { get; set; }
    public int OutstandingQuantity { get; set; } = 0;
    public string Remarks { get; set; } = string.Empty;
}
