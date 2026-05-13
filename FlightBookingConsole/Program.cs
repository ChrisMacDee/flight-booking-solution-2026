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
            var flight = FlightFactory.CreateLondonToParis();


            var processor = new CommandProcessor();

            processor.Register(new AddGeneralPassengerCommand(flight));
            processor.Register(new AddLoyaltyPassengerCommand(flight));
            processor.Register(new AddAirlineEmployeeCommand(flight));
            processor.Register((new AddDiscountedPassengerCommand(flight)));
            processor.Register(new PrintSummaryCommand(flight, new FlightSummaryFormatter()));
            processor.Register(new ExitCommand(processor));

            var policies = new ITakeOffPolicy[]
            {
                new DefaultTakeOffPolicy(),
                new RelaxedTakeOffPolicy()
            }.ToDictionary((n => n.Name));
            processor.Register(new SetTakeOffRulesCommand(flight, policies));

            while (processor.IsRunning)
            {
                processor.Process(System.Console.ReadLine() ?? string.Empty);
            }
        }
    }
}