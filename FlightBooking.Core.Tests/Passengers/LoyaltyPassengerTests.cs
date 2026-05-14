using FlightBooking.Core.Passengers;
using FlightBooking.Core.Tests.TestData;

namespace FlightBooking.Core.Tests.Passengers;

public class LoyaltyPassengerTests
{
    [Fact]
    public void Bill_WhenNotUsingPoints_ChargesBasePrice_AccruesLoyalty_TwoBags()
    {
        var route = Routes.LondonToParis();
        var passenger = new LoyaltyPassenger
        {
            LoyaltyPoints = 0,
            IsUsingLoyaltyPoints = false
        };

        var billing = passenger.Bill(route);

        Assert.Equal(new PassengerBilling(100, 5, 0, 2), billing);
        Assert.Equal(0, passenger.LoyaltyPoints);
    }

    [Fact]
    public void Bill_WhenUsingPoints_NoRevenue_RedeemsCeilingOfBasePrice_DeductsFromBalance()
    {
        var route = Routes.LondonToParis();
        route.BasePrice = 100.4;
        var passenger = new LoyaltyPassenger
        {
            LoyaltyPoints = 500,
            IsUsingLoyaltyPoints = true
        };

        var billing = passenger.Bill(route);

        Assert.Equal(new PassengerBilling(0, 0, 101, 2), billing);
        Assert.Equal(399, passenger.LoyaltyPoints);
    }

    [Fact]
    public void Bill_WhenUsingPoints_WithInsufficientBalance_AllowsBalanceToGoNegative()
    {
        // Pins current behaviour: redemption succeeds even when LoyaltyPoints < BasePrice.
        // Likely a bug worth addressing; this test exists so any fix is a deliberate change.
        var route = Routes.LondonToParis();
        var passenger = new LoyaltyPassenger
        {
            LoyaltyPoints = 10,
            IsUsingLoyaltyPoints = true
        };

        var billing = passenger.Bill(route);

        Assert.Equal(new PassengerBilling(0, 0, 100, 2), billing);
        Assert.Equal(-90, passenger.LoyaltyPoints);
    }
}
