namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class BattleAnalytic : Unit
{
    public BattleAnalytic(Health health, Power power) : base(health, power)
    {
    }

    public BattleAnalytic() : base(new Health(4), new Power(2))
    {
    }

    public override void Attack(IUnit unit)
    {
        Power = new Power(Power.Value + 2);
        base.Attack(unit);
    }

    public override Unit Clone()
    {
        return new BattleAnalytic(
            new Health(Health),
            new Power(Power));
    }
}
