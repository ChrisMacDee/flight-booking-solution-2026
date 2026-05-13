using FlightBooking.Console.Setup;
using FlightBooking.Core.Flights;

namespace FlightBooking.Console.Commands
{
    public class PrintSummaryCommand : ICommand
    {
        private readonly ScheduledFlight _flight;
        private readonly FlightSummaryFormatter _formatter;
        private readonly IReadOnlyList<Plane> _planes;

        public PrintSummaryCommand(ScheduledFlight flight, IReadOnlyList<Plane> availablePlanes,
            FlightSummaryFormatter formatter)
        {
            _flight = flight;
            _formatter = formatter;
            _planes = availablePlanes;
        }

        public string Verb => "print summary";

        public void Execute(string[] args)
        {
            var totals = _flight.CalculateTotals();
            var otherPlanes = _planes.Where((n =>
                n != _flight.Aircraft && _flight.TakeOffPolicy.MayProceed(n, _flight.FlightRoute, totals))).ToList();
            System.Console.WriteLine();
            System.Console.WriteLine(_formatter.Format(_flight, totals, otherPlanes));
        }
    }
}