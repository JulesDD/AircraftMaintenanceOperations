namespace AircraftMaintenanceOperations.Domain.Entities;

public class PurchaseRequisition : BaseEntity
{
    public Guid WorkOrderId { get; set; }
    public WorkOrder WorkOrder { get; set; }
    public PurchaseRequisitionStatus Status { get; set; }
    public Guid RequestedBy { get; set; }
    public DateTime RequisitionDateUtc { get; set; }
    public string Notes { get; set; } = string.Empty;
    private List<PurchaseRequisitionLine> PurchaseRequisitionLines { get; set; } = new List<PurchaseRequisitionLine>();

    public DomainResult Submit()
    {
        if (Status != PurchaseRequisitionStatus.Draft) throw new ArgumentException("Request cannot be in Draft status.");
        Status = PurchaseRequisitionStatus.Submitted;
        RequisitionDateUtc = DateTime.UtcNow;

        return new(true);
    }

    public DomainResult Approve()
    {
        if (Status != PurchaseRequisitionStatus.Draft) throw new ArgumentException("Request cannot be in Draft status.");
        Status = PurchaseRequisitionStatus.Approved;

        return new(true);
    }

    public DomainResult Reject()
    {
        if (Status != PurchaseRequisitionStatus.Draft) throw new ArgumentException("Request cannot be in Draft status.");
        Status = PurchaseRequisitionStatus.Rejected;

        return new(true);
    }

    public DomainResult Cancel()
    {
        if (Status != PurchaseRequisitionStatus.Draft || Status != PurchaseRequisitionStatus.Rejected) throw new ArgumentException("Request needs to be submitted to be cancelled.");
        Status = PurchaseRequisitionStatus.Cancelled;

        return new(true);
    }
}
