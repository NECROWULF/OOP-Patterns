namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;

public record Time
{
    public TimeSpan TimeSpan { get; init; }

    public Time(TimeSpan timespan)
    {
        if (timespan < TimeSpan.Zero)
        {
            throw new ArgumentException("Time must be greater than or equal to TimeSpan.Zero");
        }

        TimeSpan = timespan;
    }

    public static Time operator +(Time rhs, Time lhs) => new(rhs.TimeSpan + lhs.TimeSpan);
}
