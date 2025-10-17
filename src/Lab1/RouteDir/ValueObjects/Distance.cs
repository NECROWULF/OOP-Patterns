namespace Itmo.ObjectOrientedProgramming.Lab1.RouteDir.ValueObjects;

public class Distance
{
    public Distance(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; set; }
}
