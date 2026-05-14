using FlightBooking.Core.Flights;

namespace FlightBooking.Console.Setup;

public static class Fleet
{
    public static IReadOnlyList<Plane> AvailablePlanes()
    {
        return new List<Plane>()
        {
            new Plane { Id = 1, Name = "Antonov AN-2", NumberOfSeats = 12 },
            new Plane { Id = 2, Name = "Bombardier Q400", NumberOfSeats = 30 },
            new Plane { Id = 3, Name = "ATR 640", NumberOfSeats = 35 }
        };
    }
}