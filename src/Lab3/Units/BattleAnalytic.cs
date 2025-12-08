namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class BattleAnalytic : Unit
{
    public BattleAnalytic(Health health, Power power) : base(health, power)
    {
    }

    public override void Attack(IUnit unit)
    {
        Power = new Power(Power.Value + 2);
        base.Attack(unit);
    }

    public override IUnit Clone()
    {
        return new BattleAnalytic(
            Health.Clone(),
            Power.Clone());
    }

    public class Builder : UnitBuilder
    {
        public override IUnit Build()
        {
            if (UnitHealth == null) throw new HealthIsNotDeclaredException();
            if (UnitPower == null) throw new PowerIsNotDeclaredException();
            return ApplyModificators(new BattleAnalytic(UnitHealth, UnitPower));
        }
    }

    public class Director : IUnitBilderDirector
    {
        public UnitBuilder Direct(UnitBuilder builder)
        {
            return builder
                .WithHealth(new Health(4))
                .WithPower(new Power(2));
        }
    }
}
