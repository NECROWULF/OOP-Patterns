namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class AngryFighter : Unit
{
    public AngryFighter(Health health, Power power) : base(health, power)
    {
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        if (Health.Value > 0)
        {
            Power = new Power(Power.Value * 2);
        }
    }

    public override IUnit Clone()
    {
        return new AngryFighter(Health.Clone(), Power.Clone());
    }

    public class Builder : UnitBuilder
    {
        public override IUnit Build()
        {
            if (UnitHealth == null) throw new HealthIsNotDeclaredException();
            if (UnitPower == null) throw new PowerIsNotDeclaredException();
            return ApplyModificators(new AngryFighter(UnitHealth, UnitPower));
        }
    }

    public class Director : IUnitBilderDirector
    {
        public UnitBuilder Direct(UnitBuilder builder)
        {
            return builder
                .WithHealth(new Health(6))
                .WithPower(new Power(1));
        }
    }
}
