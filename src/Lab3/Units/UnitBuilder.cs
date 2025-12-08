using Itmo.ObjectOrientedProgramming.Lab3.Modificators;

namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public abstract class UnitBuilder
{
    private readonly List<IModificatorFactory> _modificators;

    protected UnitBuilder()
    {
        _modificators = new List<IModificatorFactory>();
    }

    protected Power? UnitPower { get; private set; }

    protected Health? UnitHealth { get; private set; }

    public UnitBuilder WithHealth(Health health)
    {
        UnitHealth = health;
        return this;
    }

    public UnitBuilder WithPower(Power power)
    {
        UnitPower = power;
        return this;
    }

    public abstract IUnit Build();

    public UnitBuilder ApplyModificator(IModificatorFactory modificator)
    {
        _modificators.Add(modificator);
        return this;
    }

    protected IUnit ApplyModificators(IUnit unit)
    {
        foreach (IModificatorFactory modificator in _modificators)
        {
            unit = modificator.ApplyModificator(unit);
        }

        return unit;
    }

    public class HealthIsNotDeclaredException : Exception;

    public class PowerIsNotDeclaredException : Exception;
}
