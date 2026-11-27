using VehicleTracker.Domain;

namespace VehicleTracker.Api.Vehicles;

public readonly record struct FuelPoint(int Odometer, decimal Quantity, bool IsFullTank);

public static class FuelStats
{
    /// <summary>
    /// Average mileage using the full-tank method: distance between the first and last full-tank fills,
    /// divided by all fuel added after the first full tank up to and including the last one.
    /// Returns null until there are at least two full-tank fills.
    /// </summary>
    public static decimal? AverageMileage(IEnumerable<FuelPoint> fills)
    {
        var ordered = fills.OrderBy(f => f.Odometer).ToList();
        var first = ordered.FindIndex(f => f.IsFullTank);
        var last = ordered.FindLastIndex(f => f.IsFullTank);
        if (first < 0 || last <= first)
        {
            return null;
        }

        var distance = ordered[last].Odometer - ordered[first].Odometer;
        var fuel = ordered.Skip(first + 1).Take(last - first).Sum(f => f.Quantity);
        if (distance <= 0 || fuel <= 0)
        {
            return null;
        }

        return Math.Round(distance / fuel, 1);
    }

    public static string MileageUnit(FuelType fuelType) => fuelType switch
    {
        FuelType.Electric => "km/kWh",
        FuelType.CNG => "km/kg",
        _ => "km/l",
    };
}
