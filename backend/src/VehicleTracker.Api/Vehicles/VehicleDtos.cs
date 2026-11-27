using System.ComponentModel.DataAnnotations;
using VehicleTracker.Domain;
using VehicleTracker.Domain.Entities;

namespace VehicleTracker.Api.Vehicles;

public record VehicleRequest(
    VehicleType VehicleType,
    [Required, StringLength(60)] string Make,
    [Required, StringLength(60)] string Model,
    [StringLength(100)] string? Variant,
    [Range(1950, 2100)] int? Year,
    [Required, StringLength(20)] string RegistrationNumber,
    [StringLength(30)] string? Vin,
    [StringLength(30)] string? EngineNumber,
    FuelType FuelType,
    [StringLength(40)] string? Color,
    DateOnly? PurchaseDate,
    [Range(0, 1_000_000_000)] decimal? PurchasePrice,
    [Range(0, 10_000_000)] int CurrentOdometer);

/// <summary>One card on the Garage screen.</summary>
public record VehicleSummaryDto(
    Guid Id,
    VehicleType VehicleType,
    string Make,
    string Model,
    string? Variant,
    int? Year,
    string RegistrationNumber,
    FuelType FuelType,
    string? Color,
    int CurrentOdometer,
    string? PhotoPath,
    decimal? AverageMileage,
    string MileageUnit,
    decimal SpendThisMonth);

public record VehicleDto(
    Guid Id,
    VehicleType VehicleType,
    string Make,
    string Model,
    string? Variant,
    int? Year,
    string RegistrationNumber,
    string? Vin,
    string? EngineNumber,
    FuelType FuelType,
    string? Color,
    DateOnly? PurchaseDate,
    decimal? PurchasePrice,
    int CurrentOdometer,
    string? PhotoPath,
    decimal? AverageMileage,
    string MileageUnit,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static VehicleDto From(Vehicle v, decimal? averageMileage) => new(
        v.Id, v.VehicleType, v.Make, v.Model, v.Variant, v.Year, v.RegistrationNumber, v.Vin, v.EngineNumber,
        v.FuelType, v.Color, v.PurchaseDate, v.PurchasePrice, v.CurrentOdometer, v.PhotoPath,
        averageMileage, FuelStats.MileageUnit(v.FuelType), v.CreatedAt, v.UpdatedAt);
}
