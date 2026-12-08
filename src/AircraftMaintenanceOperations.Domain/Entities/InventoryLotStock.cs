namespace AircraftMaintenanceOperations.Domain.Entities;

public class InventoryLotStock : BaseEntity
{
    public Guid InventoryLotId { get; private set; }
    public Guid InventoryLocationId { get; private set; }
    public InventoryLocation Location { get; private set; } = null!;
    public InventoryLot Lot { get; private set; } = null!;
    public int Quantity { get; private set; }
    public InventoryCondition Condition { get; private set; }

    public byte[] RowVersion { get; private set; } = null!;

    private InventoryLotStock() { }

    public static InventoryLotStock Create(
        InventoryLot lot,
        int quantity,
        InventoryLocation location,
        InventoryCondition condition)
    {
        if (location == null) throw new ArgumentNullException(nameof(location));
        if (!location.IsActive) throw new InvalidOperationException( "Cannot create stock in an inactive location.");
        if (location.Id == Guid.Empty) throw new ArgumentException("Inventory location ID is required.", nameof(location));
        if (lot == null) throw new ArgumentNullException(nameof(lot));
        if (lot.Id == Guid.Empty) throw new ArgumentException("Inventory lot ID is required.", nameof(lot));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (!Enum.IsDefined(condition)) throw new ArgumentException("Invalid inventory condition.", nameof(condition));
        return new InventoryLotStock
        {
            InventoryLotId = lot.Id,
            InventoryLocationId = location.Id,
            Location = location,
            Lot = lot,
            Quantity = quantity,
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
        if (quantity > Quantity) throw new InvalidOperationException("Cannot decrease quantity below zero.");
        Quantity -= quantity;
        return new(true);
    }
}
