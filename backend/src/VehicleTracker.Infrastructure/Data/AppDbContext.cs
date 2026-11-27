using Microsoft.EntityFrameworkCore;
using VehicleTracker.Domain;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<ServiceRecord> ServiceRecords => Set<ServiceRecord>();
    public DbSet<ServicePart> ServiceParts => Set<ServicePart>();
    public DbSet<FuelLog> FuelLogs => Set<FuelLog>();
    public DbSet<VehicleDocument> VehicleDocuments => Set<VehicleDocument>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
    public DbSet<Attachment> Attachments => Set<Attachment>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        // Money and quantities: 2 decimal places is enough for ₹ and litres.
        builder.Properties<decimal>().HavePrecision(18, 2);

        // Store enums as readable text ("Petrol", "Insurance") instead of numbers.
        builder.Properties<VehicleType>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<FuelType>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<ServiceType>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<FuelUnit>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<DocumentType>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<ExpenseCategory>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<ReminderSource>().HaveConversion<string>().HaveMaxLength(20);
        builder.Properties<AttachmentEntityType>().HaveConversion<string>().HaveMaxLength(20);
    }

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.HasIndex(x => x.GoogleSubjectId).IsUnique();
            e.Property(x => x.GoogleSubjectId).HasMaxLength(64);
            e.Property(x => x.Email).HasMaxLength(256);
            e.Property(x => x.Name).HasMaxLength(200);
            e.Property(x => x.PictureUrl).HasMaxLength(1000);
        });

        b.Entity<RefreshToken>(e =>
        {
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.Property(x => x.TokenHash).HasMaxLength(88);
            e.HasOne(x => x.User).WithMany(u => u.RefreshTokens).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Vehicle>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.RegistrationNumber });
            e.Property(x => x.Make).HasMaxLength(60);
            e.Property(x => x.Model).HasMaxLength(60);
            e.Property(x => x.Variant).HasMaxLength(100);
            e.Property(x => x.RegistrationNumber).HasMaxLength(20);
            e.Property(x => x.Vin).HasMaxLength(30);
            e.Property(x => x.EngineNumber).HasMaxLength(30);
            e.Property(x => x.Color).HasMaxLength(40);
            e.Property(x => x.PhotoPath).HasMaxLength(500);
            e.HasOne(x => x.User).WithMany(u => u.Vehicles).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<ServiceRecord>(e =>
        {
            e.HasIndex(x => new { x.VehicleId, x.ServiceDate });
            e.Property(x => x.Workshop).HasMaxLength(150);
            e.Property(x => x.Description).HasMaxLength(1000);
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.HasOne(x => x.Vehicle).WithMany(v => v.ServiceRecords).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<ServicePart>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(150);
            e.HasOne(x => x.ServiceRecord).WithMany(s => s.Parts).HasForeignKey(x => x.ServiceRecordId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<FuelLog>(e =>
        {
            e.HasIndex(x => new { x.VehicleId, x.Odometer });
            e.Property(x => x.Quantity).HasPrecision(10, 3);
            e.Property(x => x.PricePerUnit).HasPrecision(10, 3);
            e.Property(x => x.Station).HasMaxLength(150);
            e.Property(x => x.Notes).HasMaxLength(500);
            e.HasOne(x => x.Vehicle).WithMany(v => v.FuelLogs).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<VehicleDocument>(e =>
        {
            e.HasIndex(x => new { x.VehicleId, x.ExpiryDate });
            e.Property(x => x.DocumentNumber).HasMaxLength(60);
            e.Property(x => x.Provider).HasMaxLength(150);
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.HasOne(x => x.Vehicle).WithMany(v => v.Documents).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Expense>(e =>
        {
            e.HasIndex(x => new { x.VehicleId, x.ExpenseDate });
            e.Property(x => x.Description).HasMaxLength(500);
            e.HasOne(x => x.Vehicle).WithMany(v => v.Expenses).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Reminder>(e =>
        {
            e.HasIndex(x => new { x.VehicleId, x.IsCompleted, x.DueDate });
            e.Property(x => x.Title).HasMaxLength(150);
            e.HasOne(x => x.Vehicle).WithMany(v => v.Reminders).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Attachment>(e =>
        {
            e.HasIndex(x => new { x.EntityType, x.EntityId });
            e.Property(x => x.FileName).HasMaxLength(255);
            e.Property(x => x.ContentType).HasMaxLength(100);
            e.Property(x => x.StoragePath).HasMaxLength(500);
            e.HasOne(x => x.Vehicle).WithMany(v => v.Attachments).HasForeignKey(x => x.VehicleId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
