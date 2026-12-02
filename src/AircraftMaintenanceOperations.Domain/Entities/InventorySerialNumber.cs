namespace AircraftMaintenanceOperations.Domain.Entities;

public class InventorySerialNumber : BaseEntity
{ 
    public Guid InventoryPartId { get; private set; }
    public InventoryPart Part { get; private set; } = null!;
    public string SerialNumber { get; private set; } = string.Empty;
    public Guid? InventoryLotId { get; private set; }
    public InventoryLot? Lot { get; private set; }
    public Guid? InventoryLocationId { get; private set; }
    public InventoryLocation? Location { get; private set; }
    public InventoryCondition Condition { get; private set; }    
    public InventorySerialStatus Status { get; private set; }

    private InventorySerialNumber() { }

    public static InventorySerialNumber Create(
        Guid partId,
        InventoryPart part,
        string serialNumber,
        InventoryCondition condition,
        InventoryLocation? location = null,
        InventoryLot? lot = null)
    {
        if (partId == Guid.Empty) throw new ArgumentException("Inventory part ID is required.", nameof(partId));
        if (part is null) throw new ArgumentNullException(nameof(part));
        if (serialNumber is null) throw new ArgumentNullException(nameof(serialNumber));
        if (!Enum.IsDefined(condition)) throw new ArgumentException("Invalid condition", nameof(condition));
        if (location != null)
        {
            if (!location.IsActive) throw new InvalidOperationException("Cannot assign a serial number to an inactive location.");
            if (location.Id == Guid.Empty) throw new ArgumentException("Inventory location ID is required.", nameof(location));
        }
        if (lot != null)
        {
            if (lot.Id == Guid.Empty) throw new ArgumentException("Inventory lot ID is required.", nameof(lot));
            if (lot.InventoryPartId != part.Id) throw new InvalidOperationException("Inventory lot must belong to the same inventory part.");
        }
        if (part.TrackingMode != InventoryTrackingMode.SerialTracked) throw new InvalidOperationException("Inventory part must use serial tracking.");
        if (string.IsNullOrWhiteSpace(serialNumber)) throw new ArgumentException("Serial number is required.", nameof(serialNumber));

        return new InventorySerialNumber
        {
            InventoryPartId = part.Id,
            Part = part,
            SerialNumber = serialNumber.Trim(),
            InventoryLotId = lot?.Id,
            Lot = lot,
            InventoryLocationId = location?.Id,
            Location = location,
            Condition = condition,
            Status = InventorySerialStatus.Available
        };
    }

    public DomainResult Issue()
    {
        if(Status != InventorySerialStatus.Available) return new(false, "Serial number is not available for issue.");
        Status = InventorySerialStatus.Issued;

        return new(true);

    }
    public DomainResult Install()
    {
        if(Status != InventorySerialStatus.Issued) return new(false, "Serial number is not issued for installation.");
        Status = InventorySerialStatus.Installed;

        return new(true);
    }
    public DomainResult Remove(InventoryLocation location)
    {
        if(Status != InventorySerialStatus.Installed) return new(false, "Serial number is not installed for removal.");
        if(location is null) return new(false, "A removal location is required.");
        if (!location.IsActive) return new(false, "Cannot remove serial number to an inactive location.");
        if(location.Id == Guid.Empty) return new(false, "Inventory location ID is required.");
        
        Status = InventorySerialStatus.Removed;
        Location = location;
        InventoryLocationId = location.Id;

        return new(true);
    }
    public DomainResult SendForRepair()
    {
        if (Status != InventorySerialStatus.Removed) return new(false, "Serial number must be removed before sending for repair.");

        Status = InventorySerialStatus.UnderRepair;

        return new(true);
    }

    public DomainResult CompleteRepair(InventoryLocation location)
    {
        if (Status != InventorySerialStatus.UnderRepair) return new(false, "Serial number must be under repair to complete repair.");
        if (location is null) return new(false, "A location is required to complete repair.");
        if (!location.IsActive) return new(false, "Cannot complete repair to an inactive location.");
        if (location.Id == Guid.Empty) return new(false, "Inventory location ID is required.");
        
        Status = InventorySerialStatus.Available;
        Condition = InventoryCondition.Serviceable;
        Location = location;
        InventoryLocationId = location.Id;

        return new(true);
    }

    public DomainResult Retire()
    {
        if (Status == InventorySerialStatus.Issued || Status == InventorySerialStatus.Installed || Status == InventorySerialStatus.Retired)
            return new(false, "Serial number cannot be retired in its current status.");

        Status = InventorySerialStatus.Retired;
        return new(true);
    }
}