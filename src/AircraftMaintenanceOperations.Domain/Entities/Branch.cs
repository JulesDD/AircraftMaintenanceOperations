namespace AircraftMaintenanceOperations.Domain.Entities;

public class Branch : BaseEntity
{
    public Guid OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string AddressLine1 { get; set; } = string.Empty;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string ProvinceState { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public string Country { get; set; } = string.Empty;
    public string? AirportIcaoCode { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public BranchStatus Status { get; set; } = BranchStatus.Active;
    public Organization Organization { get; set; } = null!;
}
