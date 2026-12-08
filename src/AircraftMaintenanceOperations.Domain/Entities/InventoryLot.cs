namespace AircraftMaintenanceOperations.Domain.Entities;

public class InventoryLot : BaseEntity
{
    public Guid InventoryPartId { get; private set; }
    public InventoryPart Part { get; private set; } = null!;

    public string LotNumber { get; private set; } = string.Empty;
    public string Manufacturer { get; private set; } = string.Empty;
    public string Supplier { get; private set; } = string.Empty;

    public DateTime? ExpiryDate { get; private set; }
    public DateTime DateReceived { get; private set; }

    private InventoryLot() { }

    public static InventoryLot Create(
        InventoryPart part,
        string lotNumber,
        string manufacturer,
        string supplier,
        DateTime? expiryDate,
        DateTime dateReceived)
    {
        if (part == null) throw new ArgumentNullException(nameof(part));
        if (part.TrackingMode != InventoryTrackingMode.LotTracked) throw new InvalidOperationException("Inventory part must use lot tracking.");
        if (string.IsNullOrWhiteSpace(lotNumber)) throw new ArgumentException("Lot number is required.", nameof(lotNumber));
        if (string.IsNullOrWhiteSpace(manufacturer)) throw new ArgumentException("Manufacturer is required.", nameof(manufacturer));
        if (string.IsNullOrWhiteSpace(supplier)) throw new ArgumentException("Supplier is required.", nameof(supplier));
        if (dateReceived == default) throw new ArgumentException("Date received is required.", nameof(dateReceived));
        if (expiryDate.HasValue && expiryDate.Value.Date < dateReceived.Date) throw new ArgumentException("Expiry date cannot be earlier than the date received.", nameof(expiryDate));
        if (lotNumber.Trim().Length > 50) throw new ArgumentException("Lot number cannot exceed 50 characters.");
        if (manufacturer.Trim().Length > 50) throw new ArgumentException("Manufacturer cannot exceed 50 characters.");
        if (supplier.Trim().Length > 50) throw new ArgumentException("Supplier cannot exceed 50 characters.");


        return new InventoryLot
        {
            InventoryPartId = part.Id,
            Part = part,
            LotNumber = lotNumber.Trim(),
            Manufacturer = manufacturer.Trim(),
            Supplier = supplier.Trim(),
            ExpiryDate = expiryDate,
            DateReceived = dateReceived
        };
    }
}
