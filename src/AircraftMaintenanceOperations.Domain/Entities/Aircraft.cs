namespace AircraftMaintenanceOperations.Domain.Entities;

public class Aircraft : BaseEntity
{
    public string TailNumber { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public int Year { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string? CurrentAirport { get; set; } = string.Empty;
    public double FlightHours { get; set; }
    public string Model { get; set; } = string.Empty;
    public AircraftStatus Status { get; set; }
    public DateTime LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public Guid? CurrentPilotId { get; set; }
    public Guid? ResponsibleBranchId { get; set; }
    public Guid? CurrentBranchId { get; set; }
    public Guid? OrganizationId { get; set; }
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
        if (double.IsNaN(newFlightHours) || double.IsInfinity(newFlightHours)) return new(false, "Flight hours must be a valid number.");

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


    public DomainResult Update(
        string currentAirport,
        double currentFlightHours,
        DateTime lastMaintenanceDate,
        DateTime? nextMaintenanceDate)
    {
        if (string.IsNullOrWhiteSpace(currentAirport)) return new(false, "Current airport is required.");
        if (currentAirport.Length > 4) return new(false, "Airport code cannot exceed 4 characters.");
        if (currentAirport.Length < 3) return new(false, "Airport code must be at least 3 characters.");
        if (currentFlightHours < 0) return new(false, "Flight hours cannot be negative.");
        if (double.IsNaN(currentFlightHours) || double.IsInfinity(currentFlightHours)) return new(false, "Flight hours must be a valid number.");
        if (currentFlightHours < FlightHours) return new(false, "Flight hours cannot be less than the current recorded hours.");
        if (lastMaintenanceDate == DateTime.MinValue) return new(false, "Last maintenance date is required.");
        if (nextMaintenanceDate.HasValue && nextMaintenanceDate.Value < lastMaintenanceDate)
            return new(false, "Next maintenance date cannot be earlier than the last maintenance date.");

        CurrentAirport = currentAirport.Trim();
        FlightHours = currentFlightHours;
        LastMaintenanceDate = lastMaintenanceDate;
        NextMaintenanceDate = nextMaintenanceDate;

        return new(true);
    }


    public DomainResult ChangeCurrentBranch(Branch newCurrentBranch, string notes, Guid changedByUserId)
    {
        if (newCurrentBranch == null) return new(false, "New current branch cannot be null.");
        if (newCurrentBranch.Id == Guid.Empty) return new(false, "Current branch must have a valid ID.");
        if (newCurrentBranch.Status != BranchStatus.Active) return new(false, "Current branch must be active.");
        if (CurrentBranchId == newCurrentBranch.Id) return new(false, "The new current branch is the same as the current branch.");
        if (string.IsNullOrWhiteSpace(notes)) return new(false, "Notes are required for changing the current branch.");
        if (notes.Length > 500) return new(false, "Notes cannot exceed 500 characters.");
        if (changedByUserId == Guid.Empty) return new(false, "A valid user is required to change the current branch.");
        if (OrganizationId != newCurrentBranch.OrganizationId) return new(false, "The new current branch must belong to the same organization as the aircraft.");
        if (OrganizationId == null) return new(false, "Aircraft must belong to an organization before assigning a branch.");

        var previousBranchId = CurrentBranchId;
        CurrentBranch = newCurrentBranch;
        CurrentBranchId = newCurrentBranch.Id;
        var branchHistory = new AircraftBranchHistory
        {
            AircraftId = Id,
            PreviousBranchId = previousBranchId,
            NewBranchId = CurrentBranchId,
            ChangeType = AircraftBranchChangeType.PhysicalLocation,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow,
            Reason = notes.Trim()
        };
        BranchHistory.Add(branchHistory);
        return new(true);
    }

    public DomainResult ChangeResponsibleBranch(Branch newResponsibleBranch, string notes, Guid changedByUserId)
    {
        if (newResponsibleBranch == null) return new(false, "New responsible branch cannot be null.");
        if (newResponsibleBranch.Id == Guid.Empty) return new(false, "Responsible branch must have a valid ID.");
        if (newResponsibleBranch.Status != BranchStatus.Active) return new(false, "Responsible branch must be active.");
        if (ResponsibleBranchId == newResponsibleBranch.Id) return new(false, "The new responsible branch is the same as the current responsible branch.");
        if (string.IsNullOrWhiteSpace(notes)) return new(false, "Notes are required for changing the responsible branch.");
        if (notes.Length > 500) return new(false, "Notes cannot exceed 500 characters.");
        if (changedByUserId == Guid.Empty) return new(false, "A valid user is required to change the responsible branch.");
        if (OrganizationId != newResponsibleBranch.OrganizationId) return new(false, "The new responsible branch must belong to the same organization as the aircraft.");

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