namespace Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

public class Importance : IComparable<Importance>
{
    private const int HighValue = 50;
    private const int LowValue = -50;
    private readonly int _value;

    public Importance(int value)
    {
        _value = value;
    }

    public static Importance High()
    {
        return new Importance(HighValue);
    }

    public static Importance Mid()
    {
        return new Importance((HighValue + LowValue) / 2);
    }

    public static Importance Low()
    {
        return new Importance(LowValue);
    }

    public int CompareTo(Importance? other)
    {
        return other == null ? 1 : _value.CompareTo(other._value);
    }
}
