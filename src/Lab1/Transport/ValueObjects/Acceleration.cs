namespace Itmo.ObjectOrientedProgramming.Lab1.Transport.ValueObjects;

public record Acceleration(decimal Value)
{
    public Acceleration(Force force, Massa massa) : this(force.Value / massa.Value)
    { }
}
