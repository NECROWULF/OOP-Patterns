namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class MimicChest : Unit
{
    public MimicChest(Health health, Power power) : base(health, power)
    {
    }

    public override void Attack(IUnit unit)
    {
        if (unit.Power.Value > Power.Value)
        {
            Power = new Power(unit.Power.Value);
        }

        if (unit.Health.Value > Health.Value)
        {
            Health = new Health(unit.Health.Value);
        }

        base.Attack(unit);
    }

    public override IUnit Clone()
    {
        return new MimicChest(
            Health.Clone(),
            Power.Clone());
    }

    public class Builder : UnitBuilder
    {
        public override IUnit Build()
        {
            if (UnitHealth == null) throw new HealthIsNotDeclaredException();
            if (UnitPower == null) throw new PowerIsNotDeclaredException();
            return ApplyModificators(new MimicChest(UnitHealth, UnitPower));
        }
    }

    public class Director : IUnitBilderDirector
    {
        public UnitBuilder Direct(UnitBuilder builder)
        {
            return builder
                .WithHealth(new Health(1))
                .WithPower(new Power(1));
        }
    }
}
