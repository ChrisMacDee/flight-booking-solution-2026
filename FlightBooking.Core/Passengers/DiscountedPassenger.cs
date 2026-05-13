using FlightBooking.Core.Flights;

namespace FlightBooking.Core.Passengers;

public class DiscountedPassenger : Passenger
{
    public override PassengerBilling Bill(FlightRoute route) =>
        new(route.BasePrice / 2, 0, 0, 0);
}