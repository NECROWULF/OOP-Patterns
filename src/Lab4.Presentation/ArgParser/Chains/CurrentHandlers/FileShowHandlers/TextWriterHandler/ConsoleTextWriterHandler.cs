namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.TextWriterHandler;

public class ConsoleTextWriterHandler : WriterHandler
{
    public ConsoleTextWriterHandler(string expectedString) : base(expectedString)
    {
    }

    protected override TextWriter CreateTextWriter()
    {
        return Console.Out;
    }
}
