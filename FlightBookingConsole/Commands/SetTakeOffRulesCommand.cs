using FlightBooking.Core.Flights;
using FlightBooking.Core.TakeOffPolicies;

namespace FlightBooking.Console.Commands;

public class SetTakeOffRulesCommand(ScheduledFlight flight, IReadOnlyDictionary<string, ITakeOffPolicy> policies)
    : ICommand
{
    public string Verb => "use rules";

    public void Execute(string[] args)
    {
        // Get keys
        // Find key
        //If successful, set it, otherwise report a failure.
        var newRule = args[0];
        var match = policies.Keys
            .OrderByDescending(verb => verb.Length)
            .FirstOrDefault(verb => newRule.StartsWith(verb, StringComparison.OrdinalIgnoreCase));

        if (match != null)
        {
            var selection = policies[match];
            System.Console.WriteLine($"Setting policy to '{selection.Name}'");
            flight.SetTakeoffRules(policies[match]);
            return;
        }
        System.Console.WriteLine($"Policy name not recognised. Policy remains set: '{flight.TakeOffPolicy.Name}'");
    }
}