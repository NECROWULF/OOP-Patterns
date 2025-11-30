using Itmo.ObjectOrientedProgramming.Lab3.Modificators;

namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public class UnitBuilder<TUnit> where TUnit : Unit, new()
{
    protected IUnit Unit { get; set; }

    public UnitBuilder()
    {
        Unit = new TUnit();
    }

    public UnitBuilder<TUnit> ApplyModificator<TModificator>(
        IModificatorFactory<TModificator> modificatorFactory)
    {
        Unit = modificatorFactory.Create(Unit);
        return this;
    }

    public IUnit Build()
    {
        return Unit;
    }
}
