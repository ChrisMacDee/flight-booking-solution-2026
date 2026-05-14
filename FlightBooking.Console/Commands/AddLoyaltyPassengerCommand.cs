using System;
using FlightBooking.Core.Flights;
using FlightBooking.Core.Passengers;

namespace FlightBooking.Console.Commands
{
    public class AddLoyaltyPassengerCommand : ICommand
    {
        private readonly ScheduledFlight _flight;

        public AddLoyaltyPassengerCommand(ScheduledFlight flight) => _flight = flight;

        public string Verb => "add loyalty";

        public void Execute(string[] args)
        {
            _flight.AddPassenger(new LoyaltyPassenger
            {
                Name = args[0],
                Age = Convert.ToInt32(args[1]),
                LoyaltyPoints = Convert.ToInt32(args[2]),
                IsUsingLoyaltyPoints = Convert.ToBoolean(args[3])
            });
        }
    }
}
