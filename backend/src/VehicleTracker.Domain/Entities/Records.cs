namespace VehicleTracker.Domain.Entities;

public class ServiceRecord
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public DateOnly ServiceDate { get; set; }
    public int Odometer { get; set; }
    public ServiceType ServiceType { get; set; }
    public string? Workshop { get; set; }
    public string? Description { get; set; }
    public decimal? LabourCost { get; set; }
    public decimal TotalCost { get; set; }
    public DateOnly? NextDueDate { get; set; }
    public int? NextDueOdometer { get; set; }
    public string? Notes { get; set; }

    public List<ServicePart> Parts { get; set; } = [];
}

public class ServicePart
{
    public Guid Id { get; set; }
    public Guid ServiceRecordId { get; set; }
    public ServiceRecord ServiceRecord { get; set; } = null!;

    public string Name { get; set; } = "";
    public decimal Quantity { get; set; } = 1;
    public decimal UnitCost { get; set; }
}

public class FuelLog
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public DateOnly FillDate { get; set; }
    public int Odometer { get; set; }
    public decimal Quantity { get; set; }
    public FuelUnit Unit { get; set; }
    public decimal PricePerUnit { get; set; }
    public decimal TotalCost { get; set; }
    public bool IsFullTank { get; set; } = true;
    public string? Station { get; set; }
    public string? Notes { get; set; }
}

public class VehicleDocument
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public DocumentType DocumentType { get; set; }
    public string? DocumentNumber { get; set; }
    public string? Provider { get; set; }
    public DateOnly? IssueDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public decimal? Amount { get; set; }
    public string? Notes { get; set; }
}

public class Expense
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public DateOnly ExpenseDate { get; set; }
    public ExpenseCategory Category { get; set; }
    public decimal Amount { get; set; }
    public int? Odometer { get; set; }
    public string? Description { get; set; }
}

public class Reminder
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public ReminderSource Source { get; set; }

    /// <summary>Id of the document or service record that created this reminder, if any.</summary>
    public Guid? SourceId { get; set; }

    public string Title { get; set; } = "";
    public DateOnly? DueDate { get; set; }
    public int? DueOdometer { get; set; }
    public int? RepeatMonths { get; set; }
    public int? RepeatKm { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class Attachment
{
    public Guid Id { get; set; }
    public Guid VehicleId { get; set; }
    public Vehicle Vehicle { get; set; } = null!;

    public AttachmentEntityType EntityType { get; set; }
    public Guid EntityId { get; set; }
    public string FileName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long SizeBytes { get; set; }
    public string StoragePath { get; set; } = "";
    public DateTime UploadedAt { get; set; }
}
