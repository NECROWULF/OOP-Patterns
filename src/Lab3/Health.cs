namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Health
{
    public int Value { get; init; }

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

    public Health Decrease(int delta)
    {
        if (delta < 0)
        {
            return new Health(Value);
        }

        return new Health((Value < delta) ? 0 : Value - delta);
    }

    public Health Clone()
    {
        return new Health(Value);
    }
}
