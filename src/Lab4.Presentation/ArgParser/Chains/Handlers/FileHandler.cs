namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;

public class FileHandler : Handler
{
    private const string ExpectedString = "file";

    private readonly IHandler _handler;

    public FileHandler(IHandler handler)
    {
        _handler = handler;
    }

    protected override bool CheckString(IEnumerator<string> iterator)
    {
        return iterator.Current == ExpectedString;
    }

    protected override ChainResolveResult GetResult(IEnumerator<string> iterator)
    {
        if (iterator.MoveNext() is false)
        {
            return new ChainResolveResult.Failure("Expected second part of command");
        }

        return _handler.Apply(iterator);
    }
}
