namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Connections.Resolvers;

public abstract record ResolveResult
{
    private ResolveResult()
    {
    }

    public sealed record Success : ResolveResult;

    public sealed record Failure(string Message) : ResolveResult;
}
