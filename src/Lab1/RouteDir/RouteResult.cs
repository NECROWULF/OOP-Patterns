using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public abstract record RouteResult
{
    public sealed record Success(Time SpentTime) : RouteResult;

    public sealed record Failure(IFailure Reason) : RouteResult;
}
