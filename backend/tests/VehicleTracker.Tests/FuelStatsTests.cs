using VehicleTracker.Api.Vehicles;
using VehicleTracker.Domain;

namespace VehicleTracker.Tests;

public class FuelStatsTests
{
    [Fact]
    public void Needs_two_full_tank_fills()
    {
        Assert.Null(FuelStats.AverageMileage([new FuelPoint(1000, 30, true)]));
    }

    [Fact]
    public void Uses_distance_between_full_tanks_and_fuel_added_after_the_first()
    {
        FuelPoint[] fills =
        [
            new(1000, 40, true),   // starting point: its fuel is not counted
            new(1300, 10, false),  // partial fill: counted
            new(1600, 30, true),   // full tank: counted
        ];

        // 600 km / 40 litres = 15 km/l
        Assert.Equal(15.0m, FuelStats.AverageMileage(fills));
    }

    [Fact]
    public void Order_of_entries_does_not_matter()
    {
        FuelPoint[] fills = [new(1600, 30, true), new(1000, 40, true)];
        Assert.Equal(20.0m, FuelStats.AverageMileage(fills));
    }

    [Theory]
    [InlineData(FuelType.Petrol, "km/l")]
    [InlineData(FuelType.CNG, "km/kg")]
    [InlineData(FuelType.Electric, "km/kWh")]
    public void Mileage_unit_follows_fuel_type(FuelType fuel, string unit)
    {
        Assert.Equal(unit, FuelStats.MileageUnit(fuel));
    }
}
