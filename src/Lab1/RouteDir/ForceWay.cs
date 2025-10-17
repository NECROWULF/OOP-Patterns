using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public class ForceWay : Way
{
    public Force Force { get; protected set; }

    public ForceWay(Distance distance, Force force) : base(distance)
    {
        Force = force;
    }

    public override RouteResult Resolve(Train train)
    {
        if (train.MaxForce.Value < Force.Value)
        {
            return new RouteResult.TooLargeForce();
        }

        train.Acceleration = new Acceleration(Force, train.Massa);
        RouteResult result = train.ResolveWay(this);
        train.Acceleration = new Acceleration(0m);
        return result;
    }
}
