using Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;

public class Distance
{
    public Distance(decimal value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Distance cannot be negative");
        }

        Value = value;
    }

    public decimal Value { get; init; }

    public Distance(Distance prevDistance, Speed speed, Time time) : this(
        prevDistance.Value + (speed.Value * (decimal)time.TimeSpan.TotalSeconds))
    { }
}
