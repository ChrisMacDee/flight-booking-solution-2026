using System;
using FlightBooking.Core.Flights;

namespace FlightBooking.Core.Passengers
{
    public sealed class LoyaltyPassenger : Passenger
    {
        public int LoyaltyPoints { get; set; }
        public bool IsUsingLoyaltyPoints { get; set; }

        public override PassengerBilling Bill(FlightRoute route)
        {
            if (IsUsingLoyaltyPoints)
            {
                int redeemed = (int)Math.Ceiling(route.BasePrice);
                LoyaltyPoints -= redeemed;
                return new PassengerBilling(0, 0, redeemed, 2);
            }

            return new PassengerBilling(route.BasePrice, route.LoyaltyPointsGained, 0, 2);
        }
    }
}
