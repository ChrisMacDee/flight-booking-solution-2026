using FlightBooking.Core.Flights;
using FlightBooking.Core.Passengers;
using FlightBooking.Core.TakeOffPolicies;
using FlightBooking.Core.Tests.TestData;

namespace FlightBooking.Core.Tests.Flights;

public class ScheduledFlightTests
{
    [Fact]
    public void CalculateTotals_AggregatesAcrossMixedPassengerTypes()
    {
        var flight = new ScheduledFlight(Routes.LondonToParis());
        flight.AddPassenger(new GeneralPassenger());
        flight.AddPassenger(new LoyaltyPassenger { IsUsingLoyaltyPoints = false });
        flight.AddPassenger(new LoyaltyPassenger { IsUsingLoyaltyPoints = true, LoyaltyPoints = 500 });
        flight.AddPassenger(new AirlineEmployeePassenger());
        flight.AddPassenger(new DiscountedPassenger());

        var totals = flight.CalculateTotals();

        // General 100 + LoyaltyAccruing 100 + LoyaltyRedeeming 0 + Employee 0 + Discounted 50 = 250
        Assert.Equal(250, totals.Revenue);
        // 5 passengers * BaseCost 50 = 250
        Assert.Equal(250, totals.Cost);
        Assert.Equal(0, totals.ProfitSurplus);
        Assert.Equal(5, totals.SeatsTaken);
        Assert.Equal(1, totals.TotalEmployeesOnBoard);
        // General 1 + LoyaltyAccruing 2 + LoyaltyRedeeming 2 + Employee 1 + Discounted 0 = 6
        Assert.Equal(6, totals.Baggage);
        Assert.Equal(5, totals.LoyaltyAccrued);   // only the accruing loyalty member
        Assert.Equal(100, totals.LoyaltyRedeemed); // only the redeeming loyalty member
    }

    [Fact]
    public void CalculateTotals_OnEmptyFlight_ReturnsZeros()
    {
        var flight = new ScheduledFlight(Routes.LondonToParis());

        var totals = flight.CalculateTotals();

        Assert.Equal(new FlightTotals(0, 0, 0, 0, 0, 0, 0), totals);
    }

    [Fact]
    public void ScheduledFlight_StartsWith_DefaultTakeOffPolicy()
    {
        var flight = new ScheduledFlight(Routes.LondonToParis());

        Assert.Equal("default", flight.TakeOffPolicy.Name);
    }

    [Fact]
    public void MayProceed_DelegatesTo_CurrentTakeOffPolicy()
    {
        var flight = new ScheduledFlight(Routes.LondonToParis());
        flight.SetAircraftForRoute(new Plane { Name = "Test", NumberOfSeats = 10 });
        var recording = new RecordingPolicy();
        flight.SetTakeoffRules(recording);

        var totals = new FlightTotals(8, 0, 800, 400, 0, 0, 0);
        var result = flight.MayProceed(totals);

        Assert.True(result);
        Assert.Equal(1, recording.Calls);
        Assert.Same(totals, recording.LastTotals);
    }

    private class RecordingPolicy : ITakeOffPolicy
    {
        public string Name => "recording";
        public int Calls { get; private set; }
        public FlightTotals? LastTotals { get; private set; }

        public bool MayProceed(Plane aircraft, FlightRoute route, FlightTotals totals)
        {
            Calls++;
            LastTotals = totals;
            return true;
        }
    }
}
