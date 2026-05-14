using System;
using FlightBooking.Core.Flights;
using FlightBooking.Core.Passengers;

namespace FlightBooking.Console.Commands
{
    public class AddGeneralPassengerCommand : ICommand
    {
        private readonly ScheduledFlight _flight;

        public AddGeneralPassengerCommand(ScheduledFlight flight) => _flight = flight;

        public string Verb => "add general";

        public void Execute(string[] args)
        {
            _flight.AddPassenger(new GeneralPassenger
            {
                Name = args[0],
                Age = Convert.ToInt32(args[1])
            });
        }
    }
}
