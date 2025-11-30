namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class MimicChest : Unit
{
    public MimicChest(Health health, Power power) : base(health, power)
    {
    }

    public MimicChest() : base(new Health(1), new Power(1))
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

    public override Unit Clone()
    {
        return new MimicChest(
            new Health(Health),
            new Power(Power));
    }
}
