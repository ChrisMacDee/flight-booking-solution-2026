using FlightBooking.Console.Commands;
using FlightBooking.Console.Setup;
using FlightBooking.Core.Flights;
using FlightBooking.Core.TakeOffPolicies;

namespace FlightBooking.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            var fleet = Fleet.AvailablePlanes();
            var flight = FlightFactory.CreateLondonToParis(fleet);
            var policies = new ITakeOffPolicy[]
            {
                new DefaultTakeOffPolicy(),
                new RelaxedTakeOffPolicy()
            }.ToDictionary(n => n.Name);
            
            var processor = new CommandProcessor();

            processor.Register(new AddGeneralPassengerCommand(flight));
            processor.Register(new AddLoyaltyPassengerCommand(flight));
            processor.Register(new AddAirlineEmployeeCommand(flight));
            processor.Register((new AddDiscountedPassengerCommand(flight)));
            processor.Register(new PrintSummaryCommand(flight, fleet, new FlightSummaryFormatter()));
            processor.Register(new ExitCommand(processor));
            processor.Register(new SetTakeOffRulesCommand(flight, policies));
            
            while (processor.IsRunning)
            {
                processor.Process(System.Console.ReadLine() ?? string.Empty);
            }
        }
    }
}