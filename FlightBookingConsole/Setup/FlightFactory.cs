using FlightBooking.Core.Flights;
using FlightBooking.Core.TakeOffPolicies;

namespace FlightBooking.Console.Setup
{
    public static class FlightFactory
    {
        public static ScheduledFlight CreateLondonToParis(IReadOnlyList<Plane> fleet)
        {
            var route = new FlightRoute("London", "Paris")
            {
                BaseCost = 50,
                BasePrice = 100,
                LoyaltyPointsGained = 5,
                MinimumTakeOffPercentage = 0.7
            };

            var flight = new ScheduledFlight(route);
            flight.SetAircraftForRoute(fleet.First());
            return flight;
        }
    }
}
