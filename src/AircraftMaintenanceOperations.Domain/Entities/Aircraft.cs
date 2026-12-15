namespace AircraftMaintenanceOperations.Domain.Entities;

public class Aircraft : BaseEntity
{
    public string TailNumber { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public int Year { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string CurrentAirport { get; set; } = string.Empty;
    public double FlightHours { get; set; }
    public string Model { get; set; } = string.Empty;
    public AircraftStatus Status { get; set; }
    public DateTime LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public Guid? CurrentPilotId { get; set; }
    public Guid? ResponsibleBranchId { get; set; }
    public Guid? CurrentBranchId { get; set; }
    public Branch? ResponsibleBranch { get; set; }
    public Branch? CurrentBranch { get; set; }
    public Pilot? CurrentPilot { get; set; } = null!;
    public IEnumerable<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    public IEnumerable<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
    public ICollection<AircraftBranchHistory> BranchHistory { get; set; } = new List<AircraftBranchHistory>();

    public void Ground()
    {
        Status = AircraftStatus.Grounded;
    }

    public void UpdateMaintenanceDates(DateTime lastMaintenanceDate, DateTime nextMaintenanceDate)
    {
        LastMaintenanceDate = lastMaintenanceDate;
        NextMaintenanceDate = nextMaintenanceDate;
    }

    public void UpdateCurrentAirport(string airportCode)
    {
        CurrentAirport = airportCode;
    }

    public void ReturnToService()
    {
        Status = AircraftStatus.Operational;
    }

    public void Archive()
    {
        Status = AircraftStatus.Archived;
    }

    public DomainResult AssignPilot(Pilot pilot)
    {
        if (CurrentPilot != null) return new(false, "This aircraft already has a pilot assigned. Please unassign the current pilot first.");
        if (Status == AircraftStatus.Archived) return new(false, "Cannot assign a pilot to an archived aircraft.");
        if (Status == AircraftStatus.OutOfService) return new(false, "Cannot assign a pilot to an out-of-service aircraft. The aircraft must be returned to service first.");
        if (pilot.Id == Guid.Empty) return new(false, "Pilot must have a valid ID.");
        if (pilot.Status != EmploymentStatus.Active) return new(false, "Only active pilots maybe assigned to an aircraft.");

        CurrentPilot = pilot;
        CurrentPilotId = pilot.Id;

        return new(true);
    }

    public void UnassignPilot()
    {
        CurrentPilot = null;
        CurrentPilotId = null;
    }

    public DomainResult UpdateFlightHours(double newFlightHours)
    {
        if (newFlightHours < 0) return new(false, "Flight hours cannot be negative.");
        if (newFlightHours < FlightHours) return new(false, "Flight hours entered is less than the current hours in the system.");

        FlightHours = newFlightHours;

        return new(true);
    }
  

    public static Aircraft Create(
        string tailNumber,
        string manufacturer,
        string model,
        string serialNumber,
        int year,
        string currentAirport)
    {
        return new Aircraft
        {
            TailNumber = tailNumber,
            Manufacturer = manufacturer,
            Model = model,
            SerialNumber = serialNumber,
            Year = year,
            CurrentAirport = currentAirport,
            Status = AircraftStatus.Grounded,
            FlightHours = 0
        };
    }

    public void Update(
        string currentAirport,
        double CurrentFlightHours,
        DateTime lastMaintenanceDate,
        DateTime nextMaintenanceDate)
    {
        if(currentAirport is not null) CurrentAirport = currentAirport;
        if(lastMaintenanceDate == DateTime.MinValue) return;
        if(nextMaintenanceDate == DateTime.MinValue || nextMaintenanceDate > DateTime.MaxValue) return;
    }

    public DomainResult ChangeResponsibleBranch(Branch newResponsibleBranch, string notes, Guid changedByUserId)
    {
        if (newResponsibleBranch == null) return new(false, "New responsible branch cannot be null.");
        if (newResponsibleBranch.Id == Guid.Empty) return new(false, "Responsible branch must have a valid ID.");
        if (ResponsibleBranchId == newResponsibleBranch.Id) return new(false, "The new responsible branch is the same as the current responsible branch.");
        if (string.IsNullOrWhiteSpace(notes)) return new(false, "Notes are required for changing the responsible branch.");
        if (changedByUserId == Guid.Empty) return new(false, "A valid user is required to change the responsible branch.");

        var previousBranchId = ResponsibleBranchId;

        ResponsibleBranch = newResponsibleBranch;
        ResponsibleBranchId = newResponsibleBranch.Id;

        var branchHistory = new AircraftBranchHistory
        {
            AircraftId = Id,
            PreviousBranchId = previousBranchId,
            NewBranchId = ResponsibleBranchId,
            ChangeType = AircraftBranchChangeType.MaintenanceResponsibility,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow,
            Reason = notes
        };

        BranchHistory.Add(branchHistory);

        return new(true);
    }
}
