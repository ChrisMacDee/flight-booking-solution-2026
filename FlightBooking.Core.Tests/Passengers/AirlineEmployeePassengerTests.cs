using FlightBooking.Core.Passengers;
using FlightBooking.Core.Tests.TestData;

namespace FlightBooking.Core.Tests.Passengers;

public class AirlineEmployeePassengerTests
{
    [Fact]
    public void Bill_FlyComped_OneBag_NoRevenue_NoLoyalty()
    {
        var route = Routes.LondonToParis();
        var passenger = new AirlineEmployeePassenger();

        var billing = passenger.Bill(route);

        Assert.Equal(new PassengerBilling(0, 0, 0, 1), billing);
    }
}
