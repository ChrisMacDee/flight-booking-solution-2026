using FlightBooking.Core.Flights;

namespace FlightBooking.Console.Commands
{
    public class PrintSummaryCommand : ICommand
    {
        private readonly ScheduledFlight _flight;
        private readonly FlightSummaryFormatter _formatter;

        public PrintSummaryCommand(ScheduledFlight flight, FlightSummaryFormatter formatter)
        {
            _flight = flight;
            _formatter = formatter;
        }

        public string Verb => "print summary";

        public void Execute(string[] args)
        {
            var totals = _flight.CalculateTotals();
            System.Console.WriteLine();
            System.Console.WriteLine(_formatter.Format(_flight, totals));
        }
    }
}
