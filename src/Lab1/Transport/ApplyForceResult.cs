namespace Itmo.ObjectOrientedProgramming.Lab1.Transport;

public abstract record ApplyForceResult
{
    private ApplyForceResult() { }

    public sealed record Success : ApplyForceResult;

    public sealed record Failure(string Message) : ApplyForceResult, IFailure;
}
