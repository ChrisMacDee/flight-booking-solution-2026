namespace FlightBooking.Core.Flights
{
    public sealed record FlightTotals(
        int SeatsTaken,
        double Revenue,
        double Cost,
        int LoyaltyAccrued,
        int LoyaltyRedeemed,
        int Baggage)
    {
        public double ProfitSurplus => Revenue - Cost;
    }
}
