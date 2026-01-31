using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public class Way : IWay
{
    public Way(Distance distance)
    {
        Distance = distance;
    }

    public Distance Distance { get; protected set; }

    public virtual RouteResult Resolve(Train train)
    {
        if (train.ResolveWay(this) is TrainResult.Success)
        {
            return new RouteResult.Success(new Time(new TimeSpan(0)));
        }

        return new RouteResult.Success(new Time(new TimeSpan(0))); // TODO
    }
}
