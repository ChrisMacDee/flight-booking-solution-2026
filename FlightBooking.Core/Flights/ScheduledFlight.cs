using FlightBooking.Core.Passengers;
using FlightBooking.Core.TakeOffPolicies;

namespace FlightBooking.Core.Flights
{
    public class ScheduledFlight
    {
        public ScheduledFlight(FlightRoute flightRoute)
        {
            FlightRoute = flightRoute;
            Passengers = new List<Passenger>();
            TakeOffPolicy = new DefaultTakeOffPolicy();
        }

        public FlightRoute FlightRoute { get; private set; }
        public Plane Aircraft { get; private set; }
        public List<Passenger> Passengers { get; private set; }
        public ITakeOffPolicy TakeOffPolicy { get; private set; }

        public void AddPassenger(Passenger passenger) => Passengers.Add(passenger);

        public void SetAircraftForRoute(Plane aircraft) => Aircraft = aircraft;

        public void SetTakeoffRules(ITakeOffPolicy policy) => TakeOffPolicy = policy;
        
        public FlightTotals CalculateTotals()
        {
            double revenue = 0;
            double cost = 0;
            int loyaltyAccrued = 0;
            int loyaltyRedeemed = 0;
            int baggage = 0;
            int seats = 0;
            int employeesOnBoard = 0;
            
            foreach (var passenger in Passengers)
            {
                var billing = passenger.Bill(FlightRoute);
                revenue += billing.Revenue;
                loyaltyAccrued += billing.LoyaltyAccrued;
                loyaltyRedeemed += billing.LoyaltyRedeemed;
                baggage += billing.Baggage;
                cost += FlightRoute.BaseCost;
                seats++;
                
                if(passenger is AirlineEmployeePassenger) employeesOnBoard++;
            }

            return new FlightTotals(seats, employeesOnBoard, revenue, cost, loyaltyAccrued, loyaltyRedeemed, baggage);
        }

        public bool MayProceed(FlightTotals totals) =>
            TakeOffPolicy.MayProceed(Aircraft, FlightRoute, totals);
    }
}
