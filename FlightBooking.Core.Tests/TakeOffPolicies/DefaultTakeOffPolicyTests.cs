using FlightBooking.Core.Flights;
using FlightBooking.Core.TakeOffPolicies;
using FlightBooking.Core.Tests.TestData;

namespace FlightBooking.Core.Tests.TakeOffPolicies;

public class DefaultTakeOffPolicyTests
{
    private readonly DefaultTakeOffPolicy _policy = new();
    private readonly Plane _plane = new() { Name = "Test", NumberOfSeats = 10 };
    private readonly FlightRoute _route = Routes.LondonToParis();

    [Fact]
    public void Name_Is_Default()
    {
        Assert.Equal("default", _policy.Name);
    }

    [Fact]
    public void MayProceed_True_WhenProfitable_UnderCapacity_AboveMinimumOccupancy()
    {
        var totals = new FlightTotals(SeatsTaken: 8, TotalEmployeesOnBoard: 0,
            Revenue: 800, Cost: 400, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.True(_policy.MayProceed(_plane, _route, totals));
    }

    [Fact]
    public void MayProceed_False_WhenRevenueDoesNotExceedCost()
    {
        var totals = new FlightTotals(SeatsTaken: 8, TotalEmployeesOnBoard: 0,
            Revenue: 100, Cost: 400, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.False(_policy.MayProceed(_plane, _route, totals));
    }

    [Fact]
    public void MayProceed_True_WhenSeatsTakenEqualsCapacity()
    {
        var totals = new FlightTotals(SeatsTaken: 10, TotalEmployeesOnBoard: 0,
            Revenue: 1000, Cost: 400, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.True(_policy.MayProceed(_plane, _route, totals));
    }

    [Fact]
    public void MayProceed_False_WhenSeatsTakenExceedsCapacity()
    {
        var totals = new FlightTotals(SeatsTaken: 11, TotalEmployeesOnBoard: 0,
            Revenue: 1100, Cost: 400, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.False(_policy.MayProceed(_plane, _route, totals));
    }

    [Fact]
    public void MayProceed_False_WhenBelowMinimumOccupancy()
    {
        // 5/10 = 0.5, below the 0.7 minimum on the route
        var totals = new FlightTotals(SeatsTaken: 5, TotalEmployeesOnBoard: 0,
            Revenue: 500, Cost: 100, LoyaltyAccrued: 0, LoyaltyRedeemed: 0, Baggage: 0);

        Assert.False(_policy.MayProceed(_plane, _route, totals));
    }
}
