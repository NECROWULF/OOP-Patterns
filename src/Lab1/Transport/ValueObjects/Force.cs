namespace Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

public class Force
{
    public Force(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; set; }
}
