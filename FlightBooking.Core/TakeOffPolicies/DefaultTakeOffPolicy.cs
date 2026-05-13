using FlightBooking.Core.Flights;

namespace FlightBooking.Core.TakeOffPolicies;

public class DefaultTakeOffPolicy : TakeOffPolicy
{
    public bool MayProceed(Plane aircraft, FlightRoute route, FlightTotals totals) =>
        totals.ProfitSurplus > 0
        && totals.SeatsTaken < aircraft.NumberOfSeats
        && totals.SeatsTaken / (double)aircraft.NumberOfSeats > route.MinimumTakeOffPercentage;
    
}