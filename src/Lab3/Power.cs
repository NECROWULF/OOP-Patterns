namespace Itmo.ObjectOrientedProgramming.Lab3;

public record Power(int Value)
{
    public Power(Power other)
    {
        Value = other.Value;
    }
}
