namespace Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

public class Speed
{
    public Speed(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; set; }
}
