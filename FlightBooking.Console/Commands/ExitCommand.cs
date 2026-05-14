namespace FlightBooking.Console.Commands
{
    public class ExitCommand : ICommand
    {
        private readonly CommandProcessor _processor;

        public ExitCommand(CommandProcessor processor) => _processor = processor;

        public string Verb => "exit";

        public void Execute(string[] args) => _processor.Stop();
    }
}
