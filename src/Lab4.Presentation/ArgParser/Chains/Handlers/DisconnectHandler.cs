using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.DisconnectDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;

public class DisconnectHandler : Handler
{
    private const string ExpectedString = "disconnect";

    protected override bool CheckString(IEnumerator<string> iterator)
    {
        return iterator.Current == ExpectedString;
    }

    protected override ChainResolveResult GetResult(IEnumerator<string> iterator)
    {
        return new ChainResolveResult.Success(new Disconnect());
    }
}
