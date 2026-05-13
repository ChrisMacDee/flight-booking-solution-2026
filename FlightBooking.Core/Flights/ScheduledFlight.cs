using FlightBooking.Core.Passengers;

namespace FlightBooking.Core.Flights
{
    public class ScheduledFlight
    {
        public ScheduledFlight(FlightRoute flightRoute)
        {
            FlightRoute = flightRoute;
            Passengers = new List<Passenger>();
        }

        public FlightRoute FlightRoute { get; private set; }
        public Plane Aircraft { get; private set; }
        public List<Passenger> Passengers { get; private set; }

        public void AddPassenger(Passenger passenger) => Passengers.Add(passenger);

        public void SetAircraftForRoute(Plane aircraft) => Aircraft = aircraft;

        public FlightTotals CalculateTotals()
        {
            double revenue = 0;
            double cost = 0;
            int loyaltyAccrued = 0;
            int loyaltyRedeemed = 0;
            int baggage = 0;
            int seats = 0;

            foreach (var passenger in Passengers)
            {
                var billing = passenger.Bill(FlightRoute);
                revenue += billing.Revenue;
                loyaltyAccrued += billing.LoyaltyAccrued;
                loyaltyRedeemed += billing.LoyaltyRedeemed;
                baggage += billing.Baggage;
                cost += FlightRoute.BaseCost;
                seats++;
            }

            return new FlightTotals(seats, revenue, cost, loyaltyAccrued, loyaltyRedeemed, baggage);
        }

        public bool MayProceed(FlightTotals totals) =>
            totals.ProfitSurplus > 0
            && totals.SeatsTaken < Aircraft.NumberOfSeats
            && totals.SeatsTaken / (double)Aircraft.NumberOfSeats > FlightRoute.MinimumTakeOffPercentage;
    }
}
