using Itmo.ObjectOrientedProgramming.Lab3.Modificators;

namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public class UnitBuilder<TUnit> where TUnit : Unit, new()
{
    protected Unit Unit { get; set; }

    public UnitBuilder()
    {
        Unit = new TUnit();
    }

    public UnitBuilder<TUnit> ApplyModificator<TModificator>(IModificatorFactory<TModificator> modificatorFactory)
    {
        Unit = modificatorFactory.Create(Unit);
        return this;
    }

    public UnitBuilder<TUnit> CastSpell(ISpell spell)
    {
        spell.Cast(Unit);
        return this;
    }

    public Unit Build()
    {
        return Unit;
    }
}
