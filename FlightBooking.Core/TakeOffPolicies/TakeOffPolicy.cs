using FlightBooking.Core.Flights;

namespace FlightBooking.Core.TakeOffPolicies;

public interface TakeOffPolicy
{
    bool MayProceed(Plane aircraft, FlightRoute route, FlightTotals totals);
}