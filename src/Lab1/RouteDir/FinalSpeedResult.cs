namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public abstract record FinalSpeedResult
{
    private FinalSpeedResult() { }

    public sealed record Success : FinalSpeedResult;

    public sealed record Failure(string Message) : FinalSpeedResult, IFailure;
}
