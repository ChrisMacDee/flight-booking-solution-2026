using FlightBooking.Core.Passengers;
using FlightBooking.Core.Tests.TestData;

namespace FlightBooking.Core.Tests.Passengers;

public class DiscountedPassengerTests
{
    [Fact]
    public void Bill_HalfBasePrice_NoBaggage_NoLoyalty()
    {
        var route = Routes.LondonToParis();
        var passenger = new DiscountedPassenger();

        var billing = passenger.Bill(route);

        Assert.Equal(new PassengerBilling(50, 0, 0, 0), billing);
    }
}
