using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Transport;

public abstract record TrainResult
{
    private TrainResult() { }

    public sealed record Success(Time SpentTime) : TrainResult;

    public sealed record TooLargeForce : TrainResult, IFailure;

    public sealed record InvalidSpeed : TrainResult, IFailure;
}
