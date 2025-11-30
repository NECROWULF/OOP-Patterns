namespace Itmo.ObjectOrientedProgramming.Lab3;

public record Health
{
    public int Value { get; private set; }

    public Health(int value)
    {
        if (value < 0)
        {
            Value = 0;
        }
        else
        {
            Value = value;
        }
    }

    public void Decrease(int delta)
    {
        if (delta < 0)
        {
            return;
        }

        Value = Value < delta ? 0 : Value - delta;
    }

    public Health(Health other)
    {
        Value = other.Value;
    }
}
