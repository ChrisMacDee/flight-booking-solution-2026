namespace FlightBooking.Console.Tests.TestSupport;

internal sealed class CapturedConsole : IDisposable
{
    private readonly TextWriter _previous = System.Console.Out;
    private readonly StringWriter _writer = new();

    public CapturedConsole() => System.Console.SetOut(_writer);

    public override string ToString() => _writer.ToString();

    public void Dispose() => System.Console.SetOut(_previous);
}
