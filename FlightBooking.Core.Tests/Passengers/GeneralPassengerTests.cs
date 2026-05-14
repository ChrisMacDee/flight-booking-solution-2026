using FlightBooking.Core.Passengers;
using FlightBooking.Core.Tests.TestData;

namespace FlightBooking.Core.Tests.Passengers;

public class GeneralPassengerTests
{
    [Fact]
    public void Bill_ChargesBasePrice_AccruesNoLoyalty_OneBag()
    {
        var route = Routes.LondonToParis();
        var passenger = new GeneralPassenger();

        var billing = passenger.Bill(route);

        Assert.Equal(new PassengerBilling(100, 0, 0, 1), billing);
    }
}
