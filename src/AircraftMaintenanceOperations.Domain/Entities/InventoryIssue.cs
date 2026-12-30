namespace AircraftMaintenanceOperations.Domain.Entities;


public class InventoryIssue : BaseEntity
{
    public Guid InventoryPartId { get; private set; }
    public InventoryPart InventoryPart { get; private set; } = null!;
    public Guid WorkOrderId { get; private set; }
    public WorkOrder WorkOrder { get; private set; } = null!;
    public Guid InventoryLocationId { get; private set; }
    public InventoryLocation InventoryLocation { get; private set; } = null!;
    public InventoryCondition Condition { get; private set; }
    public Guid? MaterialRequestLineId { get; private set; }
    public MaterialRequestLine? MaterialRequestLine { get; private set; }
    public int QuantityIssued { get; private set; }
    public Guid IssuedByUserId { get; private set; }
    public DateTime DateIssued { get; private set; }
    public string? Notes { get; private set; }

    private InventoryIssue() {}

    public static InventoryIssue Create(
        Guid inventoryPartId,
        Guid workOrderId,
        Guid inventoryLocationId,
        InventoryCondition condition,
        int quantityIssued,
        Guid issuedByUserId,
        DateTime dateIssued,
        string? notes)
    {
        if (inventoryPartId == Guid.Empty) throw new ArgumentException("Inventory part ID is required.");
        if (workOrderId == Guid.Empty) throw new ArgumentException("Work order ID is required.");
        if (inventoryLocationId == Guid.Empty) throw new ArgumentException("Inventory location ID is required.");
        if (issuedByUserId == Guid.Empty) throw new ArgumentException("Issuing user ID is required.");
        if (quantityIssued <= 0) throw new ArgumentOutOfRangeException(nameof(quantityIssued));
        if (!Enum.IsDefined(condition)) throw new ArgumentOutOfRangeException(nameof(condition));
        if (dateIssued == default) throw new ArgumentException("Issue date is required.", nameof(dateIssued));

        return new InventoryIssue
        {
            InventoryPartId = inventoryPartId,
            WorkOrderId = workOrderId,
            InventoryLocationId = inventoryLocationId,
            Condition = condition,
            QuantityIssued = quantityIssued,
            IssuedByUserId = issuedByUserId,
            DateIssued = dateIssued,
            Notes = notes
        };
    }
}
