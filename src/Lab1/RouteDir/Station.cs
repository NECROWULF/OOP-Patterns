using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir;

public class Station : IRoutePart
{
    public Station(Speed maxSpeed)
    {
        MaxSpeed = maxSpeed;
    }

    public Speed MaxSpeed { get; private set; }

    public RouteResult Resolve(Train train)
    {
        if (train.Speed.Value > MaxSpeed.Value)
        {
            return new RouteResult.Failure(new StationResult.Failure("too much speed"));
        }

        return new RouteResult.Success(new Time(new TimeSpan(0)));
    }
}
