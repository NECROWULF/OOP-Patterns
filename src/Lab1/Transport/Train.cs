using Itmo.ObjectOrientedProgramming.Lab1.RouteDir;
using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Transport;

public class Train
{
    public Speed Speed { get; private set; }

    public Acceleration Acceleration { get; private set; }

    public Massa Massa { get; }

    public Force MaxForce { get; }

    public Train(Massa massa, Force maxForce)
    {
        Acceleration = new Acceleration(0m);
        Massa = massa;
        MaxForce = maxForce;
        Speed = new Speed(0m);
    }

    private static readonly Time DeltaT = new Time(new TimeSpan(TimeSpan.TicksPerSecond));

    public TrainResult ResolveWay(IWay way)
    {
        var spentTime = new Time(new TimeSpan(0));
        var passedDistance = new Distance(0m);
        while (passedDistance.Value < way.Distance.Value)
        {
            Speed += new Speed(Acceleration, DeltaT);
            if (Speed.Value < 0 || (Acceleration.Value == 0 && Speed.Value == 0))
            {
                return new TrainResult.Failure("speed < 0");
            }

            passedDistance += new Distance(Speed, DeltaT);
            spentTime += DeltaT;
        }

        return new TrainResult.Success(spentTime);
    }

    public ApplyForceResult ApplyForce(Force force)
    {
        if (force.Value > MaxForce.Value)
        {
            return new ApplyForceResult.Failure("too much force");
        }

        Acceleration = new Acceleration(force, Massa);

        return new ApplyForceResult.Success();
    }

    public void DeApplyForce()
    {
        Acceleration = new Acceleration(0m);
    }
}
