using FlightBooking.Core.Flights;

namespace FlightBooking.Core.TakeOffPolicies;

public class RelaxedTakeOffPolicy : ITakeOffPolicy
{
    public string Name => "relaxed";

    public bool MayProceed(Plane aircraft, FlightRoute route, FlightTotals totals)
    {
        var minPassengersRequired = aircraft.NumberOfSeats * route.MinimumTakeOffPercentage;
        var employeesCoverMinimum = totals.TotalEmployeesOnBoard > minPassengersRequired;
        var revenueOk = totals.ProfitSurplus > 0 || employeesCoverMinimum;

        return revenueOk
               && totals.SeatsTaken <= aircraft.NumberOfSeats
               && totals.SeatsTaken / (double)aircraft.NumberOfSeats > route.MinimumTakeOffPercentage;
    }

}