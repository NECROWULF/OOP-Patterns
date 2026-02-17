namespace Itmo.ObjectOrientedProgramming.Lab1.Transport;

public abstract record ApplyForceResult
{
    private ApplyForceResult() { }

    public sealed record Success : ApplyForceResult;

    public sealed record TooMuchForce : ApplyForceResult, IFailure;
}
