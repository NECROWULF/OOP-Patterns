namespace Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

public record Massa
{
    public Massa(decimal value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Massa cannot be negative");
        }

        Value = value;
    }

    public decimal Value { get; init; }
}
