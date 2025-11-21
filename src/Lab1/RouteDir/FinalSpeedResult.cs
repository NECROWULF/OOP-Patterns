namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public abstract record FinalSpeedResult
{
    public sealed record Success : FinalSpeedResult;

    public sealed record TooLargeSpeed : FinalSpeedResult,  IFailure;
}
