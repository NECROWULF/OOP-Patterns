namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public abstract record StationResult
{
    private StationResult()
    {
    }

    public sealed record Success : StationResult;

    public sealed record Failure(string Message) : StationResult, IFailure;
}
