using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modificators;

public class MagicShield : Unit
{
    private readonly IUnit _unit;

    public bool HasShield { get; private set; }

    public MagicShield(IUnit unit) : base(unit.Health, unit.Power)
    {
        _unit = unit;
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
            _unit.TakeDamage(damage);
        }
    }

    public override IUnit Clone()
    {
        return new MagicShield(_unit.Clone());
    }

    public class Factory : IModificatorFactory<MagicShield>
    {
        public IUnit Create(IUnit unit)
        {
            return new MagicShield(unit);
        }
    }
}
