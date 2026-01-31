using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public class ForceWay : IWay
{
    public Force Force { get; protected set; }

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
        if (result is TrainResult.Success success)
        {
            return new RouteResult.Success(success.SpentTime);
        }
        else if (result is IFailure trainFailure)
        {
            return new RouteResult.Failure(trainFailure);
        }
        else
        {
            throw new Exception("Unexpected result type");
        }
    }

    public Distance Distance { get; }
}
