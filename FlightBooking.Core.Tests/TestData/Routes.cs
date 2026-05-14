using FlightBooking.Core.Flights;

namespace FlightBooking.Core.Tests.TestData;

internal static class Routes
{
    public static FlightRoute LondonToParis() => new("London", "Paris")
    {
        BasePrice = 100,
        BaseCost = 50,
        LoyaltyPointsGained = 5,
        MinimumTakeOffPercentage = 0.7
    };
}
