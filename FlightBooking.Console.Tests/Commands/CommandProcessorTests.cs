using FlightBooking.Console.Commands;
using FlightBooking.Console.Tests.TestSupport;

namespace FlightBooking.Console.Tests.Commands;

[Collection("Console")]
public class CommandProcessorTests
{
    [Fact]
    public void Process_DispatchesTo_RegisteredCommand_AndPassesArgs()
    {
        var spy = new RecordingCommand("add general");
        var processor = new CommandProcessor();
        processor.Register(spy);

        processor.Process("add general John 30");

        Assert.Equal(1, spy.CallCount);
        Assert.Equal(new[] { "John", "30" }, spy.LastArgs);
    }

    [Fact]
    public void Process_MatchesLongestVerb_WhenMultipleAreAPrefix()
    {
        var addGeneral = new RecordingCommand("add general");
        var add = new RecordingCommand("add");
        var processor = new CommandProcessor();
        processor.Register(add);
        processor.Register(addGeneral);

        processor.Process("add general John 30");

        Assert.Equal(1, addGeneral.CallCount);
        Assert.Equal(0, add.CallCount);
    }

    [Fact]
    public void Process_VerbMatchingIsCaseInsensitive()
    {
        var spy = new RecordingCommand("exit");
        var processor = new CommandProcessor();
        processor.Register(spy);

        processor.Process("EXIT");

        Assert.Equal(1, spy.CallCount);
    }

    [Fact]
    public void Process_UnknownInput_WritesUnknownMessage_AndDoesNotDispatch()
    {
        var spy = new RecordingCommand("add general");
        var processor = new CommandProcessor();
        processor.Register(spy);
        using var stdout = new CapturedConsole();

        processor.Process("nope");

        Assert.Equal(0, spy.CallCount);
        Assert.Contains("UNKNOWN INPUT", stdout.ToString());
    }

    [Fact]
    public void Process_EmptyInput_WritesUnknownMessage()
    {
        var processor = new CommandProcessor();
        processor.Register(new RecordingCommand("exit"));
        using var stdout = new CapturedConsole();

        processor.Process(string.Empty);

        Assert.Contains("UNKNOWN INPUT", stdout.ToString());
    }

    [Fact]
    public void Stop_TogglesIsRunningToFalse()
    {
        var processor = new CommandProcessor();
        Assert.True(processor.IsRunning);

        processor.Stop();

        Assert.False(processor.IsRunning);
    }

    private class RecordingCommand : ICommand
    {
        public RecordingCommand(string verb) => Verb = verb;
        public string Verb { get; }
        public int CallCount { get; private set; }
        public string[] LastArgs { get; private set; } = Array.Empty<string>();

        public void Execute(string[] args)
        {
            CallCount++;
            LastArgs = args;
        }
    }
}
