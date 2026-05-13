using FlightBooking.Core.Flights;

namespace FlightBooking.Core.Passengers
{
    public sealed class GeneralPassenger : Passenger
    {
        public override PassengerBilling Bill(FlightRoute route) =>
            new(route.BasePrice, 0, 0, 1);
    }
}
