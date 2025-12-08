namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class UndeadHorror : Unit
{
    private bool _wasReborned;

    public UndeadHorror(Health health, Power power) : base(health, power)
    {
        _wasReborned = false;
    }

    private UndeadHorror(Health health, Power power, bool wasReborned) : base(health, power)
    {
        _wasReborned = wasReborned;
    }

    public override void TakeDamage(int damage)
    {
        base.TakeDamage(damage);
        if (Health.Value < 0 && !_wasReborned)
        {
            _wasReborned = true;
            Health = new Health(1);
        }
    }

    public override IUnit Clone()
    {
        return new UndeadHorror(Health.Clone(), Power.Clone(), _wasReborned);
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
                .WithHealth(new Health(4))
                .WithPower(new Power(4));
        }
    }
}
