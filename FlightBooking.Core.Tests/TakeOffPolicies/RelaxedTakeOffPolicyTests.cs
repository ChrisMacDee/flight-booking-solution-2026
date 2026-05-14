using FlightBooking.Core.Flights;
using FlightBooking.Core.TakeOffPolicies;
using FlightBooking.Core.Tests.TestData;

namespace FlightBooking.Core.Tests.TakeOffPolicies;

public class RelaxedTakeOffPolicyTests
{
    private readonly RelaxedTakeOffPolicy _policy = new();
    private readonly Plane _plane = new() { Name = "Test", NumberOfSeats = 10 };
    private readonly FlightRoute _route = Routes.LondonToParis();

    [Fact]
    public void Name_Is_Relaxed()
    {
        Assert.Equal("relaxed", _policy.Name);
    }

    [Fact]
    public void MayProceed_True_WhenProfitable_LikeDefault()
    {
        var totals = new FlightTotals(SeatsTaken: 8, TotalEmployeesOnBoard: 0,
            Revenue: 800, Cost: 400, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.True(_policy.MayProceed(_plane, _route, totals));
    }

    [Fact]
    public void MayProceed_True_WhenLossButEmployeesExceedMinimumRequired()
    {
        // 10 seats * 0.7 = 7 minimum required. 8 employees clears that, revenue is in the red.
        var totals = new FlightTotals(SeatsTaken: 8, TotalEmployeesOnBoard: 8,
            Revenue: 0, Cost: 400, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.True(_policy.MayProceed(_plane, _route, totals));
    }

    [Fact]
    public void MayProceed_False_WhenLossAndEmployeesDoNotMeetMinimum()
    {
        // 7 employees equals the minimum required; rule requires strictly greater than.
        var totals = new FlightTotals(SeatsTaken: 8, TotalEmployeesOnBoard: 7,
            Revenue: 0, Cost: 400, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.False(_policy.MayProceed(_plane, _route, totals));
    }

    [Fact]
    public void MayProceed_False_WhenAboveCapacity_EvenWithManyEmployees()
    {
        var totals = new FlightTotals(SeatsTaken: 11, TotalEmployeesOnBoard: 8,
            Revenue: 1100, Cost: 100, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.False(_policy.MayProceed(_plane, _route, totals));
    }

    [Fact]
    public void MayProceed_False_WhenBelowMinimumOccupancy_EvenIfEmployeesPresent()
    {
        // 4 employees still doesn't push occupancy above 70%, and isn't enough to clear minPassengersRequired.
        var totals = new FlightTotals(SeatsTaken: 4, TotalEmployeesOnBoard: 4,
            Revenue: 800, Cost: 100, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.False(_policy.MayProceed(_plane, _route, totals));
    }
}
