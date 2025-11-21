using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modificators;

public class MagicShield : Unit
{
    public Unit Unit { get; private set; }

    public bool HasShield { get; private set; }

    public MagicShield(Unit unit) : base(unit.Health, unit.Power)
    {
        Unit = unit;
        HasShield = true;
    }

    public override void TakeDamage(int damage)
    {
        if (HasShield)
        {
            HasShield = false;
        }
        else
        {
            Unit.TakeDamage(damage);
        }
    }

    public override Unit Clone()
    {
        return new MagicShield(Unit.Clone());
    }

    public class Factory : IModificatorFactory<MagicShield>
    {
        public Unit Create(Unit unit)
        {
            return new MagicShield(unit);
        }
    }
}
