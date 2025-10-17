namespace Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

public class Acceleration
{
    public Acceleration(decimal value)
    {
        Value = value;
    }

    public Acceleration(Force force, Massa massa)
    {
        Value = force.Value / massa.Value;
    }

    public decimal Value { get; set; }
}
