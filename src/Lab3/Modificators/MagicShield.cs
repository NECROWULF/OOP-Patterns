using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modificators;

public class MagicShield : IUnit
{
    public Health Health
    {
        get => _unit.Health;
        set => _unit.Health = value;
    }

    public Power Power
    {
        get => _unit.Power;
        set => _unit.Power = value;
    }

    private readonly IUnit _unit;

    private bool _hasShield;

    public MagicShield(IUnit unit)
    {
        _unit = unit;
        _hasShield = true;
    }

    private MagicShield(IUnit unit, bool hasShield)
    {
        _unit = unit;
        _hasShield = hasShield;
    }

    public void Attack(IUnit unit)
    {
        _unit.Attack(unit);
    }

    public void TakeDamage(int damage)
    {
        if (_hasShield)
        {
            _hasShield = false;
        }
        else
        {
            _unit.TakeDamage(damage);
        }
    }

    public IUnit Clone()
    {
        return new MagicShield(_unit.Clone(), _hasShield);
    }

    public class Factory : IModificatorFactory
    {
        public IUnit ApplyModificator(IUnit unit)
        {
            return new MagicShield(unit);
        }
    }
}
