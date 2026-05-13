namespace FlightBooking.Console.Commands
{
    public interface ICommand
    {
        string Verb { get; }
        void Execute(string[] args);
    }
}
