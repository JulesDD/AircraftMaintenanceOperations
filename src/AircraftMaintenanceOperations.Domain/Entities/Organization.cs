namespace AircraftMaintenanceOperations.Domain.Entities;

public class Organization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public OrganizationStatus Status { get; set; } = OrganizationStatus.Active;
    public ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
