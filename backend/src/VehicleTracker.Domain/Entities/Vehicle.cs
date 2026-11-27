namespace VehicleTracker.Domain.Entities;

public class Vehicle
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public VehicleType VehicleType { get; set; }
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public string? Variant { get; set; }
    public int? Year { get; set; }
    public string RegistrationNumber { get; set; } = "";
    public string? Vin { get; set; }
    public string? EngineNumber { get; set; }
    public FuelType FuelType { get; set; }
    public string? Color { get; set; }
    public DateOnly? PurchaseDate { get; set; }
    public decimal? PurchasePrice { get; set; }
    public int CurrentOdometer { get; set; }
    public string? PhotoPath { get; set; }

    /// <summary>Deleting a vehicle archives it, so its history is kept.</summary>
    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<ServiceRecord> ServiceRecords { get; set; } = [];
    public List<FuelLog> FuelLogs { get; set; } = [];
    public List<VehicleDocument> Documents { get; set; } = [];
    public List<Expense> Expenses { get; set; } = [];
    public List<Reminder> Reminders { get; set; } = [];
    public List<Attachment> Attachments { get; set; } = [];

    /// <summary>Odometer readings only move forward; call this whenever a log with a reading is saved.</summary>
    public void RecordOdometer(int reading)
    {
        if (reading > CurrentOdometer)
        {
            CurrentOdometer = reading;
        }
    }
}
