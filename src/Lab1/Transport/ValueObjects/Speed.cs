using Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

public record Speed(decimal Value)
{
    public static Speed operator +(Speed speed1, Speed speed2)
    {
        return new Speed(speed1.Value + speed2.Value);
    }

    public Speed(Speed prevSpeed, Acceleration acceleration, Time time) : this(
        prevSpeed.Value + (acceleration.Value * (decimal)time.TimeSpan.TotalSeconds))
    { }
}
