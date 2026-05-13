using FlightBooking.Core.Flights;

namespace FlightBooking.Console.Commands
{
    public class PrintSummaryCommand : ICommand
    {
        private readonly ScheduledFlight _flight;

        public PrintSummaryCommand(ScheduledFlight flight) => _flight = flight;

        public string Verb => "print summary";

        public void Execute(string[] args)
        {
            System.Console.WriteLine();
            System.Console.WriteLine(_flight.GetSummary());
        }
    }
}
