using System;
using FlightBooking.Core.Flights;
using FlightBooking.Core.Passengers;

namespace FlightBooking.Console.Commands
{
    public class AddAirlineEmployeeCommand : ICommand
    {
        private readonly ScheduledFlight _flight;

        public AddAirlineEmployeeCommand(ScheduledFlight flight) => _flight = flight;

        public string Verb => "add airline";

        public void Execute(string[] args)
        {
            _flight.AddPassenger(new AirlineEmployeePassenger
            {
                Name = args[0],
                Age = Convert.ToInt32(args[1])
            });
        }
    }
}
