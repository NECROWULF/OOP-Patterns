namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;

public class Time
{
    public Time(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; set; }
}
