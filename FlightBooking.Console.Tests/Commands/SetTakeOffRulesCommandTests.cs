using FlightBooking.Console.Commands;
using FlightBooking.Console.Tests.TestSupport;
using FlightBooking.Core.Flights;
using FlightBooking.Core.TakeOffPolicies;

namespace FlightBooking.Console.Tests.Commands;

[Collection("Console")]
public class SetTakeOffRulesCommandTests
{
    private readonly Dictionary<string, ITakeOffPolicy> _policies = new()
    {
        ["default"] = new DefaultTakeOffPolicy(),
        ["relaxed"] = new RelaxedTakeOffPolicy()
    };

    [Fact]
    public void Execute_SwitchesPolicy_WhenNameMatches()
    {
        var flight = NewFlight();
        Assert.Equal("default", flight.TakeOffPolicy.Name);
        var command = new SetTakeOffRulesCommand(flight, _policies);
        using var stdout = new CapturedConsole();

        command.Execute(new[] { "relaxed" });

        Assert.Equal("relaxed", flight.TakeOffPolicy.Name);
        Assert.Contains("Setting policy to 'relaxed'", stdout.ToString());
    }

    [Fact]
    public void Execute_LeavesPolicyUnchanged_WhenNameNotRecognised()
    {
        var flight = NewFlight();
        var command = new SetTakeOffRulesCommand(flight, _policies);
        using var stdout = new CapturedConsole();

        command.Execute(new[] { "nonsense" });

        Assert.Equal("default", flight.TakeOffPolicy.Name);
        Assert.Contains("not recognised", stdout.ToString());
    }

    private static ScheduledFlight NewFlight() =>
        new(new FlightRoute("London", "Paris") { MinimumTakeOffPercentage = 0.7 });
}
