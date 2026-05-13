using FlightBooking.Core.Flights;

namespace FlightBooking.Core.Passengers
{
    public abstract class Passenger
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public abstract PassengerBilling Bill(FlightRoute route);
    }

    public sealed record PassengerBilling(double Revenue, int LoyaltyAccrued, int LoyaltyRedeemed, int Baggage);

    public enum PassengerType
    {
        General,
        LoyaltyMember,
        AirlineEmployee
    }
}
