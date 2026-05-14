using System;
using System.Linq;
using System.Text;
using FlightBooking.Core.Passengers;

namespace FlightBooking.Core.Flights
{
    public class FlightSummaryFormatter
    {
        private static readonly string VerticalWhiteSpace = Environment.NewLine + Environment.NewLine;
        private static readonly string NewLine = Environment.NewLine;
        private const string Indentation = "    ";
        
        public string Format(ScheduledFlight flight, FlightTotals totals, IReadOnlyList<Plane> otherPlanes)
        {
            var sb = new StringBuilder();

            AppendHeader(sb, flight);
            AppendPassengerCounts(sb, flight, totals);
            AppendBaggage(sb, totals);
            AppendFinancials(sb, totals);
            AppendLoyalty(sb, totals);
            AppendTakeOffDecision(sb, flight, totals, otherPlanes);

            return sb.ToString();
        }

        private static void AppendHeader(StringBuilder sb, ScheduledFlight flight)
        {
            sb.Append("Flight summary for ").Append(flight.FlightRoute.Title);
            sb.Append(VerticalWhiteSpace);
        }

        private static void AppendPassengerCounts(StringBuilder sb, ScheduledFlight flight, FlightTotals totals)
        {
            sb.Append("Total passengers: ").Append(totals.SeatsTaken).Append(NewLine);
            sb.Append(Indentation).Append("General sales: ").Append(flight.Passengers.OfType<GeneralPassenger>().Count()).Append(NewLine);
            sb.Append(Indentation).Append("Loyalty member sales: ").Append(flight.Passengers.OfType<LoyaltyPassenger>().Count()).Append(NewLine);
            sb.Append(Indentation).Append("Airline employee comps: ").Append(flight.Passengers.OfType<AirlineEmployeePassenger>().Count()).Append(NewLine);
            sb.Append(Indentation).Append("Discounted passengers: ").Append(flight.Passengers.OfType<DiscountedPassenger>().Count());
        }

        private static void AppendBaggage(StringBuilder sb, FlightTotals totals)
        {
            sb.Append(VerticalWhiteSpace);
            sb.Append("Total expected baggage: ").Append(totals.Baggage);
        }

        private static void AppendFinancials(StringBuilder sb, FlightTotals totals)
        {
            sb.Append(VerticalWhiteSpace);
            sb.Append("Total revenue from flight: ").Append(totals.Revenue).Append(NewLine);
            sb.Append("Total costs from flight: ").Append(totals.Cost).Append(NewLine);
            sb.Append(totals.ProfitSurplus > 0 ? "Flight generating profit of: " : "Flight losing money of: ").Append(totals.ProfitSurplus);
        }

        private static void AppendLoyalty(StringBuilder sb, FlightTotals totals)
        {
            sb.Append(VerticalWhiteSpace);
            sb.Append("Total loyalty points given away: ").Append(totals.LoyaltyAccrued).Append(NewLine);
            sb.Append("Total loyalty points redeemed: ").Append(totals.LoyaltyRedeemed).Append(NewLine);
        }

        private static void AppendTakeOffDecision(StringBuilder sb, ScheduledFlight flight, FlightTotals totals, IReadOnlyList<Plane> otherPlanes)
        {
            sb.Append(VerticalWhiteSpace);

            var mayProceed = flight.MayProceed(totals);
            sb.Append(mayProceed ? "THIS FLIGHT MAY PROCEED" : "THIS FLIGHT MAY NOT PROCEED").Append(NewLine);

            if (mayProceed) return;
            if (!otherPlanes.Any()) return;
            sb.Append("Other more suitable aircraft are:").Append(NewLine);

            foreach (var plane in otherPlanes)
            {
                sb.Append($"{plane.Name} could handle this flight.").Append(NewLine);
            }
        }
    }
}
