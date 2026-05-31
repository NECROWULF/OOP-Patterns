namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Power
{
    public int Value { get; init; }

    public Power(int value)
    {
        Value = value;
    }

    public Power Clone()
    {
        return new Power(Value);
    }
}
