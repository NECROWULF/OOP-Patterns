using Itmo.ObjectOrientedProgramming.Lab1.RouteDir;
using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Transport;

public class Train
{
    public Speed Speed { get; private set; }

    public Acceleration Acceleration { get; set; }

    public Massa Massa { get; private set; }

    public Force MaxForce { get; private set; }

    public Train(Massa massa, Force maxForce)
    {
        Acceleration = new Acceleration(0m);
        Massa = massa;
        MaxForce = maxForce;
        Speed = new Speed(0m);
    }

    public Train(Train train)
    {
        throw new NotImplementedException();
    }

    private const decimal DeltaT = 1m;

    public RouteResult ResolveWay(Way way)
    {
        var spentTime = new Time(0);
        var passedDistance = new Distance(0m);
        while (passedDistance.Value < way.Distance.Value)
        {
            if (Speed.Value < 0 || (Acceleration.Value == 0 && Speed.Value == 0))
            {
                return new RouteResult.NegativeSpeed();
            }

            Speed.Value += Acceleration.Value * DeltaT;
            passedDistance.Value += Speed.Value * DeltaT;
            spentTime.Value += DeltaT;
        }

        return new RouteResult.Success(spentTime);
    }
}
