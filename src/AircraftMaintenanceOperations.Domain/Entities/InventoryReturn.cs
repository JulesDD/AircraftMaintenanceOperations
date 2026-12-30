namespace AircraftMaintenanceOperations.Domain.Entities;

public class InventoryReturn : BaseEntity
{
    public Guid WorkOrderId { get; set; }
    public WorkOrder WorkOrder { get; set; }
    public InventoryReturnStatus Status { get; private set; }
    public DateTime? ReturnDate { get; set; }
    public Guid ReturnedFromTechnicianId { get; set; }
    public Technician ReturnedFromTechnician { get; set; } = null!;
    private List<InventoryReturnLine> InventoryReturnLines { get; set; } = new List<InventoryReturnLine>();

    public DomainResult AddLine()
    { 
    }

    public DomainResult Submit()
    {
    }

    public DomainResult Receive()
    {
    }

    public DomainResult Reject()
    {
    }
}
