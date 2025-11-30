using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modificators;

public class AttackMaster : IUnit
{
    private readonly IUnit _unit;

    public AttackMaster(IUnit unit)
    {
        _unit = unit;
    }

    public void Attack(IUnit unit)
    {
        _unit.Attack(unit);
        if (unit.Health.Value > 0)
        {
            _unit.Attack(unit);
        }
    }

    public void TakeDamage(int damage)
    {
        _unit.TakeDamage(damage);
    }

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

    public IUnit Clone()
    {
        return new AttackMaster(_unit.Clone());
    }

    public class Factory : IModificatorFactory<AttackMaster>
    {
        public IUnit Create(IUnit unit)
        {
            return new AttackMaster(unit);
        }
    }
}
