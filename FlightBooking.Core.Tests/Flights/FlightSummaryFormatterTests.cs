using FlightBooking.Core.Flights;
using FlightBooking.Core.Passengers;
using FlightBooking.Core.Tests.TestData;

namespace FlightBooking.Core.Tests.Flights;

public class FlightSummaryFormatterTests
{
    private readonly FlightSummaryFormatter _formatter = new();

    [Fact]
    public void Format_Includes_RouteTitle_And_PerTypeCounts()
    {
        var flight = NewFlight();
        flight.AddPassenger(new GeneralPassenger());
        flight.AddPassenger(new GeneralPassenger());
        flight.AddPassenger(new LoyaltyPassenger());
        flight.AddPassenger(new AirlineEmployeePassenger());
        flight.AddPassenger(new DiscountedPassenger());

        var output = _formatter.Format(flight, flight.CalculateTotals(), Array.Empty<Plane>());

        Assert.Contains("Flight summary for London to Paris", output);
        Assert.Contains("General sales: 2", output);
        Assert.Contains("Loyalty member sales: 1", output);
        Assert.Contains("Airline employee comps: 1", output);
        Assert.Contains("Discounted passengers: 1", output);
    }

    [Fact]
    public void Format_ShowsProceed_AndSuppressesAlternatives_WhenFlightMayProceed()
    {
        var flight = NewFlight();
        for (var i = 0; i < 8; i++) flight.AddPassenger(new GeneralPassenger());

        var alternatives = new List<Plane> { new() { Name = "Bombardier Q400", NumberOfSeats = 30 } };
        var output = _formatter.Format(flight, flight.CalculateTotals(), alternatives);

        Assert.Contains("THIS FLIGHT MAY PROCEED", output);
        Assert.DoesNotContain("Other more suitable aircraft", output);
        Assert.DoesNotContain("Bombardier Q400", output);
    }

    [Fact]
    public void Format_ListsAlternatives_WhenFlightMayNotProceed_AndAlternativesGiven()
    {
        // 1 passenger on a 10-seat plane with a 70% minimum is below minimum occupancy.
        var flight = NewFlight();
        flight.AddPassenger(new GeneralPassenger());

        var alternatives = new List<Plane>
        {
            new() { Name = "Bombardier Q400", NumberOfSeats = 30 },
            new() { Name = "ATR 640", NumberOfSeats = 35 }
        };

        var output = _formatter.Format(flight, flight.CalculateTotals(), alternatives);

        Assert.Contains("FLIGHT MAY NOT PROCEED", output);
        Assert.Contains("Other more suitable aircraft are:", output);
        Assert.Contains("Bombardier Q400 could handle this flight.", output);
        Assert.Contains("ATR 640 could handle this flight.", output);
    }

    [Fact]
    public void Format_OmitsAlternativesSection_WhenAlternativesListIsEmpty()
    {
        var flight = NewFlight();
        flight.AddPassenger(new GeneralPassenger());

        var output = _formatter.Format(flight, flight.CalculateTotals(), Array.Empty<Plane>());

        Assert.Contains("FLIGHT MAY NOT PROCEED", output);
        Assert.DoesNotContain("Other more suitable aircraft", output);
    }

    private static ScheduledFlight NewFlight()
    {
        var flight = new ScheduledFlight(Routes.LondonToParis());
        flight.SetAircraftForRoute(new Plane { Name = "Test", NumberOfSeats = 10 });
        return flight;
    }
}
