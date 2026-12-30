namespace AircraftMaintenanceOperations.Domain.Entities;

public class WorkOrderMaterialUsageDeclaration : BaseEntity
{
    public Guid WorkOrderId { get; set; }
    public WorkOrder WorkOrder { get; set; }
    public Guid TechnicianId { get; set; }
    public Technician Technician { get; set; }
    public DateTime SubmissionDate { get; set; }
    public MaterialUsageDeclarationStatus Status { get; set; }
    public string Description { get; set; }
    public List<WorkOrderMaterialUsageDeclarationLine> Lines { get; set; } = new List<WorkOrderMaterialUsageDeclarationLine>();

    public DomainResult AddLine(Guid workOrderId, Guid technicianId, string description, int quantity)
    {
        if (workOrderId == Guid.Empty) throw new ArgumentException("Please provide a workOrderId.");
        if (technicianId == Guid.Empty) throw new ArgumentException("Please provide a technicianId.");
        if (!string.IsNullOrEmpty(description)) throw new ArgumentException("Please add a description.");

        var line = WorkOrderMaterialUsageDeclarationLine.Create(workOrderId, quantity);

        Lines.Add(line);
        return new(true);
    }

    public DomainResult Submit()
    {
        if (Status != MaterialUsageDeclarationStatus.Draft) throw new ArgumentException("Request should be in draft status.");
        Status = MaterialUsageDeclarationStatus.Submitted;

        return new(true);
    }
}
