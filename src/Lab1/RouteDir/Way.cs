using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public sealed class Way : IWay
{
    public Way(Distance distance)
    {
        Distance = distance;
    }

    public Distance Distance { get; private set; }

    public RouteResult Resolve(Train train)
    {
        if (train.ResolveWay(this) is TrainResult.Success success)
        {
            return new RouteResult.Success(success.SpentTime);
        }

        if (train.ResolveWay(this) is IFailure failure)
        {
            return new RouteResult.Failure(failure);
        }

        throw new UnreachableException();
    }
}
