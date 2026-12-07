namespace AircraftMaintenanceOperations.Domain.Entities;

public class InventorySerialNumberHistory : BaseEntity
{
    public Guid InventorySerialNumberId { get; private set; }
    public InventorySerialNumber SerialNumber { get; private set; } = null!;
    public InventorySerialStatus? PreviousStatus { get; private set; }
    public InventorySerialStatus NewStatus { get; private set; }
    public InventoryCondition? PreviousCondition { get; private set; }
    public InventoryCondition NewCondition { get; private set; }
    public Guid PerformedByUserId { get; private set; }
    public DateTime OccurredAtUtc { get; private set; }
    public string? Reason { get; private set; }
    public Guid? WorkOrderId { get; private set; }
    private InventorySerialNumberHistory() { }
    public static InventorySerialNumberHistory Create(
        InventorySerialNumber serialNumber,
        InventorySerialStatus? previousStatus,
        InventorySerialStatus newStatus,
        InventoryCondition? previousCondition,
        InventoryCondition newCondition,
        Guid performedByUserId,
        DateTime occurredAtUtc,
        string? reason = null,
        Guid? workOrderId = null)
    {
        if (serialNumber is null) throw new ArgumentNullException(nameof(serialNumber));
        if (!Enum.IsDefined(newStatus)) throw new ArgumentException("Invalid new status", nameof(newStatus));
        if (!Enum.IsDefined(newCondition)) throw new ArgumentException("Invalid new condition", nameof(newCondition));
        if (performedByUserId == Guid.Empty) throw new ArgumentException("Performed by user ID is required.", nameof(performedByUserId));
        if (occurredAtUtc == default) throw new ArgumentException("Occurred at UTC is required.", nameof(occurredAtUtc));
        if (previousStatus.HasValue && !Enum.IsDefined(previousStatus.Value)) throw new ArgumentException("Invalid previous status.");
        if (previousCondition.HasValue && !Enum.IsDefined(previousCondition.Value)) throw new ArgumentException("Invalid previous condition.");
        if (workOrderId == Guid.Empty) throw new ArgumentException("Invalid work order ID.");
        if (occurredAtUtc.Kind != DateTimeKind.Utc) throw new ArgumentException("Timestamp must be UTC.");

        return new InventorySerialNumberHistory
        {
            InventorySerialNumberId = serialNumber.Id,
            SerialNumber = serialNumber,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            PreviousCondition = previousCondition,
            NewCondition = newCondition,
            PerformedByUserId = performedByUserId,
            OccurredAtUtc = occurredAtUtc,
            Reason = reason?.Trim(),
            WorkOrderId = workOrderId
        };
    }
}
