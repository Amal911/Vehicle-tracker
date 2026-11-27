using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VehicleTracker.Api.Auth;
using VehicleTracker.Api.Vehicles;
using VehicleTracker.Domain.Entities;
using VehicleTracker.Infrastructure.Data;

namespace VehicleTracker.Api.Controllers;

[ApiController]
[Route("api/vehicles")]
public partial class VehiclesController(AppDbContext db, ICurrentUser currentUser, TimeProvider clock) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VehicleSummaryDto>>> List(CancellationToken ct)
    {
        var userId = currentUser.Id;
        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var monthStart = new DateOnly(today.Year, today.Month, 1);

        var rows = await db.Vehicles.AsNoTracking()
            .Where(v => v.UserId == userId && !v.IsArchived)
            .OrderBy(v => v.CreatedAt)
            .Select(v => new
            {
                Vehicle = v,
                Fills = v.FuelLogs.Select(f => new { f.Odometer, f.Quantity, f.IsFullTank }).ToList(),
                FuelSpend = v.FuelLogs.Where(f => f.FillDate >= monthStart).Sum(f => f.TotalCost),
                ServiceSpend = v.ServiceRecords.Where(s => s.ServiceDate >= monthStart).Sum(s => s.TotalCost),
                OtherSpend = v.Expenses.Where(e => e.ExpenseDate >= monthStart).Sum(e => e.Amount),
            })
            .ToListAsync(ct);

        return rows.Select(r =>
        {
            var v = r.Vehicle;
            var mileage = FuelStats.AverageMileage(r.Fills.Select(f => new FuelPoint(f.Odometer, f.Quantity, f.IsFullTank)));
            return new VehicleSummaryDto(
                v.Id, v.VehicleType, v.Make, v.Model, v.Variant, v.Year, v.RegistrationNumber, v.FuelType, v.Color,
                v.CurrentOdometer, v.PhotoPath, mileage, FuelStats.MileageUnit(v.FuelType),
                r.FuelSpend + r.ServiceSpend + r.OtherSpend);
        }).ToList();
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VehicleDto>> Get(Guid id, CancellationToken ct)
    {
        var vehicle = await FindOwnedAsync(id, ct, tracking: false);
        if (vehicle is null)
        {
            return NotFound();
        }

        var fills = await db.FuelLogs.AsNoTracking()
            .Where(f => f.VehicleId == id)
            .Select(f => new FuelPoint(f.Odometer, f.Quantity, f.IsFullTank))
            .ToListAsync(ct);

        return VehicleDto.From(vehicle, FuelStats.AverageMileage(fills));
    }

    [HttpPost]
    public async Task<ActionResult<VehicleDto>> Create(VehicleRequest request, CancellationToken ct)
    {
        var userId = currentUser.Id;
        var registration = NormalizeRegistration(request.RegistrationNumber);
        if (await RegistrationInUseAsync(userId, registration, exceptId: null, ct))
        {
            return Conflict(new ProblemDetails { Title = $"You already have a vehicle with registration {registration}." });
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var vehicle = new Vehicle { Id = Guid.NewGuid(), UserId = userId, CreatedAt = now };
        Apply(vehicle, request, registration, now);

        db.Vehicles.Add(vehicle);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(Get), new { id = vehicle.Id }, VehicleDto.From(vehicle, null));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VehicleDto>> Update(Guid id, VehicleRequest request, CancellationToken ct)
    {
        var vehicle = await FindOwnedAsync(id, ct, tracking: true);
        if (vehicle is null)
        {
            return NotFound();
        }

        var registration = NormalizeRegistration(request.RegistrationNumber);
        if (await RegistrationInUseAsync(vehicle.UserId, registration, exceptId: id, ct))
        {
            return Conflict(new ProblemDetails { Title = $"You already have a vehicle with registration {registration}." });
        }

        Apply(vehicle, request, registration, clock.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync(ct);

        return await Get(id, ct);
    }

    /// <summary>Archives the vehicle. Its history stays in the database.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Archive(Guid id, CancellationToken ct)
    {
        var vehicle = await FindOwnedAsync(id, ct, tracking: true);
        if (vehicle is null)
        {
            return NotFound();
        }

        vehicle.IsArchived = true;
        vehicle.UpdatedAt = clock.GetUtcNow().UtcDateTime;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private Task<Vehicle?> FindOwnedAsync(Guid id, CancellationToken ct, bool tracking)
    {
        var userId = currentUser.Id;
        var query = tracking ? db.Vehicles : db.Vehicles.AsNoTracking();
        return query.SingleOrDefaultAsync(v => v.Id == id && v.UserId == userId && !v.IsArchived, ct);
    }

    private Task<bool> RegistrationInUseAsync(Guid userId, string registration, Guid? exceptId, CancellationToken ct) =>
        db.Vehicles.AnyAsync(v => v.UserId == userId && !v.IsArchived && v.RegistrationNumber == registration
                                  && (exceptId == null || v.Id != exceptId), ct);

    private static void Apply(Vehicle v, VehicleRequest r, string registration, DateTime now)
    {
        v.VehicleType = r.VehicleType;
        v.Make = r.Make.Trim();
        v.Model = r.Model.Trim();
        v.Variant = Clean(r.Variant);
        v.Year = r.Year;
        v.RegistrationNumber = registration;
        v.Vin = Clean(r.Vin)?.ToUpperInvariant();
        v.EngineNumber = Clean(r.EngineNumber)?.ToUpperInvariant();
        v.FuelType = r.FuelType;
        v.Color = Clean(r.Color);
        v.PurchaseDate = r.PurchaseDate;
        v.PurchasePrice = r.PurchasePrice;
        v.CurrentOdometer = r.CurrentOdometer;
        v.UpdatedAt = now;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>Upper-cases and collapses repeated spaces: " ka 01  ab 1234 " becomes "KA 01 AB 1234".</summary>
    private static string NormalizeRegistration(string value) => Spaces().Replace(value.Trim(), " ").ToUpperInvariant();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}
