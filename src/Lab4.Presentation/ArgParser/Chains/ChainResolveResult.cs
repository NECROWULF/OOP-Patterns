using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains;

public abstract record ChainResolveResult
{
    private ChainResolveResult()
    {
    }

    public record Success(ICommand Command) : ChainResolveResult;

    public record Failure(string Message) : ChainResolveResult;
}
