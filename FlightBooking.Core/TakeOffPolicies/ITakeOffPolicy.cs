using FlightBooking.Core.Flights;

namespace FlightBooking.Core.TakeOffPolicies;

public interface ITakeOffPolicy
{
    public string Name {
        get;
    }
    
    bool MayProceed(Plane aircraft, FlightRoute route, FlightTotals totals);
}