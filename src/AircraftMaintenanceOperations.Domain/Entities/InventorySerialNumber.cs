namespace AircraftMaintenanceOperations.Domain.Entities;

public class InventorySerialNumber : BaseEntity
{ 
    public Guid InventorySerialNumberId { get; private set; }
    public Guid InventoryPartId { get; private set; }
    public string SerialNumber { get; private set; } = string.Empty;
    public Guid InventoryLocationId { get; private set; }
    public InventoryCondition Condition { get; private set; }
    public InventorySta
}
