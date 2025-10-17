using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public class Way : IRoutePart
{
    public Way(Distance distance)
    {
        Distance = distance;
    }

    public Distance Distance { get; protected set; }

    public virtual RouteResult Resolve(Train train)
    {
        return train.ResolveWay(this);
    }
}
