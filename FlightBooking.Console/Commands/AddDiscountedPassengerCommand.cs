using System;
using FlightBooking.Core.Flights;
using FlightBooking.Core.Passengers;

namespace FlightBooking.Console.Commands
{
    public class AddDiscountedPassengerCommand : ICommand
    {
        private readonly ScheduledFlight _flight;

        public AddDiscountedPassengerCommand(ScheduledFlight flight) => _flight = flight;

        public string Verb => "add discounted";

        public void Execute(string[] args)
        {
            _flight.AddPassenger(new DiscountedPassenger()
            {
                Name = args[0],
                Age = Convert.ToInt32(args[1])
            });
        }
    }
}
