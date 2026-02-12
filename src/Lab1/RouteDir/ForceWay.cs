using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;
using System.Diagnostics;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public class ForceWay : IWay
{
    public Force Force { get; init; }

    public ForceWay(Distance distance, Force force)
    {
        Distance = distance;
        Force = force;
    }

    public RouteResult Resolve(Train train)
    {
        ApplyForceResult applyForceResult = train.ApplyForce(Force);
        if (applyForceResult is ApplyForceResult.TooMuchForce forceFailure)
        {
            return new RouteResult.Failure(forceFailure);
        }

        TrainResult result = train.ResolveWay(this);
        train.DeApplyForce();
        return result switch
        {
            TrainResult.Success success => new RouteResult.Success(success.SpentTime),
            IFailure trainFailure => new RouteResult.Failure(trainFailure),
            _ => throw new UnreachableException(),
        };
    }

    public Distance Distance { get; }
}
