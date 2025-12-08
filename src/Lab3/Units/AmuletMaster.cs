using Itmo.ObjectOrientedProgramming.Lab3.Modificators;

namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class AmuletMaster : IUnit
{
    private readonly IUnit _thisUnit;

    public Health Health
    {
        get => _thisUnit.Health;
        set => _thisUnit.Health = value;
    }

    public Power Power
    {
        get => _thisUnit.Power;
        set => _thisUnit.Power = value;
    }

    public AmuletMaster(Health health, Power power) : this(new Unit(health, power))
    {
        _thisUnit = new MagicShield(new AttackMaster(_thisUnit));
    }

    private AmuletMaster(IUnit thisUnit)
    {
        _thisUnit = thisUnit;
    }

    public IUnit Clone()
    {
        return new AmuletMaster(
            Health.Clone(),
            Power.Clone());
    }

    public void Attack(IUnit unit)
    {
        _thisUnit.Attack(unit);
    }

    public void TakeDamage(int damage)
    {
        _thisUnit.TakeDamage(damage);
    }

    public class Builder : UnitBuilder
    {
        public override IUnit Build()
        {
            if (UnitHealth == null) throw new HealthIsNotDeclaredException();
            if (UnitPower == null) throw new PowerIsNotDeclaredException();
            return ApplyModificators(new AmuletMaster(UnitHealth, UnitPower));
        }
    }

    public class Director : IUnitBilderDirector
    {
        public UnitBuilder Direct(UnitBuilder builder)
        {
            return builder
                .WithHealth(new Health(2))
                .WithPower(new Power(2));
        }
    }
}
