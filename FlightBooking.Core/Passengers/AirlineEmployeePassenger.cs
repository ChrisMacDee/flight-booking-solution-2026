using FlightBooking.Core.Flights;

namespace FlightBooking.Core.Passengers
{
    public sealed class AirlineEmployeePassenger : Passenger
    {
        public override PassengerBilling Bill(FlightRoute route) =>
            new(0, 0, 0, 1);
    }
}
