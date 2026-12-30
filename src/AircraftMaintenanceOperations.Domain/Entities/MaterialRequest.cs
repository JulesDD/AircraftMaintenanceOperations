namespace AircraftMaintenanceOperations.Domain.Entities;

public class MaterialRequest : BaseEntity
{
    public Guid WorkOrderId { get; private set; }
    public WorkOrder WorkOrder { get; set; } = null!;
    public MaterialRequestStatus Status { get; private set; }
    public DateTime? SubmissionDate { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public Guid? RejectedByUserId { get; set; }
    public DateTime? RejectionDate { get; set; }
    public Guid RequestedByUserId { get; set; }
    private List<MaterialRequestLine> Lines { get; set; } = new List<MaterialRequestLine>();

    public DomainResult AddLine(Guid inventoryPartId, int requestedQuantity)
    {
        if (inventoryPartId == Guid.Empty) throw new ArgumentException("Inventory part ID is required.");
        if (requestedQuantity <= 0) throw new ArgumentException("Requested quantity must be greater than zero.");

        var line = MaterialRequestLine.Create(inventoryPartId, requestedQuantity);
        
        Lines.Add(line);
        return new(true);
    }

    public DomainResult RemoveLine(Guid lineId)
    {
        var line = Lines.FirstOrDefault(l => l.Id == lineId);
        if (line == null) throw new ArgumentException("Line not found.");
        Lines.Remove(line);
        return new(true);
    }

    public DomainResult Submit()
    {
        if (Status != MaterialRequestStatus.Draft) throw new ArgumentException("Only draft requests can be submitted.");
        if (!Lines.Any()) throw new ArgumentException("Cannot submit a request with no lines.");
        Status = MaterialRequestStatus.Submitted;
        SubmissionDate = DateTime.UtcNow;
        return new(true);
    }

    public DomainResult Approve(Guid approvedByUserId)
    {
        if (approvedByUserId == Guid.Empty) throw new ArgumentNullException("Please provide the user that approved the request.");
        if (Status != MaterialRequestStatus.Draft) throw new ArgumentException("Request cannot be in Draft status.");

        Status = MaterialRequestStatus.Approved;
        return new(true);
    }

    public DomainResult Reject(Guid rejectedByUserId, string reason)
    {
        if (rejectedByUserId == Guid.Empty) throw new ArgumentException("Please provide the user that rejected the request.");
        if (reason == null) throw new ArgumentNullException("Please provide some documentation to the request.");
        if (Status != MaterialRequestStatus.Draft) throw new ArgumentException("Request should be in Drafted status.");
        Status = MaterialRequestStatus.Rejected;
        return new(true);
    }

    public DomainResult Cancel()
    {
        if (Status != MaterialRequestStatus.Draft && Status != MaterialRequestStatus.Submitted) throw new ArgumentException("Request needs to be submitted to be cancelled.");
        Status = MaterialRequestStatus.Cancelled;
        return new(true);
    }
}
