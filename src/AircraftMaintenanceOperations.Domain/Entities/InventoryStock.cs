namespace AircraftMaintenanceOperations.Domain.Entities;

public class InventoryStock : BaseEntity
{
    public Guid InventoryPartId { get; private set; }
    public InventoryPart Part { get; private set; } = null!;
    public int Quantity { get; private set; }
    public Guid InventoryLocationId { get; private set; }
    public InventoryLocation Location { get; private set; } = null!;
    public InventoryCondition Condition { get; private set; }

    public byte[] RowVersion { get; private set; } = null!;
    private InventoryStock() { }
    public static InventoryStock Create(
        InventoryPart part, 
        int quantity, 
        InventoryLocation location, 
        InventoryCondition condition)
    {
        if (part == null) throw new ArgumentNullException(nameof(part));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (location == null) throw new ArgumentNullException(nameof(location));
        if (!location.IsActive) throw new InvalidOperationException("Cannot create stock in an inactive location.");
        if (!Enum.IsDefined(condition)) throw new ArgumentOutOfRangeException(nameof(condition));
        if (part.TrackingMode != InventoryTrackingMode.Untracked) throw new InvalidOperationException("Inventory stock records can only be created for untracked parts.");
        if (part.Id == Guid.Empty) throw new ArgumentException("Inventory part ID is required.", nameof(part));
        if (location.Id == Guid.Empty) throw new ArgumentException("Inventory location ID is required.", nameof(location));
        if (part.Id == Guid.Empty) throw new ArgumentException("Inventory part ID is required.", nameof(part));
        if (part.TrackingMode != InventoryTrackingMode.Untracked) throw new InvalidOperationException("Inventory stock records can only be created for untracked parts.");

        return new InventoryStock
        {
            InventoryPartId = part.Id,
            Part = part,
            Quantity = quantity,
            InventoryLocationId = location.Id,
            Location = location,
            Condition = condition
        };
    }

    public DomainResult IncreaseQuantity(int quantity, InventoryLocation location)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        ArgumentNullException.ThrowIfNull(location);

        if (location.Id != InventoryLocationId) throw new InvalidOperationException("Inventory location does not match the stock record.");
        if (!location.IsActive) throw new InvalidOperationException("Cannot increase quantity in an inactive location.");

        Quantity += quantity;

        return new(true);
    }

    public DomainResult DecreaseQuantity(int quantity)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (quantity > Quantity) throw new InvalidOperationException("Insufficient stock quantity.");
        Quantity -= quantity;
        return new(true);
    }
}
