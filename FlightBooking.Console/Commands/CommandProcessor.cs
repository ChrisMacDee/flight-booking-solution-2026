using System;
using System.Collections.Generic;
using System.Linq;

namespace FlightBooking.Console.Commands
{
    public class CommandProcessor
    {
        private readonly Dictionary<string, ICommand> _commands = new();

        public bool IsRunning { get; private set; } = true;

        public void Register(ICommand command) => _commands[command.Verb] = command;

        public void Stop() => IsRunning = false;

        public void Process(string input)
        {
            var match = _commands.Keys
                .OrderByDescending(verb => verb.Length)
                .FirstOrDefault(verb => input.StartsWith(verb, StringComparison.OrdinalIgnoreCase));

            if (match is null)
            {
                WriteUnknownInput();
                return;
            }

            var remainder = input.Length > match.Length ? input[(match.Length + 1)..] : string.Empty;
            var args = remainder.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            _commands[match].Execute(args);
        }

        private static void WriteUnknownInput()
        {
            var previous = System.Console.ForegroundColor;
            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.WriteLine("UNKNOWN INPUT");
            System.Console.ForegroundColor = previous;
        }
    }
}
