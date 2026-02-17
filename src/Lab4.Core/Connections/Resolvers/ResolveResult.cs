namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers;

public abstract record ResolveResult
{
    private ResolveResult()
    {
    }

    public record Success : ResolveResult;

    public record Failure(string Message) : ResolveResult;
}
