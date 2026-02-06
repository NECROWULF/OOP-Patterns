namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;

public record Pin
{
    public int Value { get; private set; }

    public Pin(int value)
    {
        if (value < 0 || value > 9999)
        {
            throw new ArgumentException("pin must be between 1000 and 9999");
        }

        Value = value;
    }

    public bool Check(Pin other)
    {
        return Value == other.Value;
    }
}
