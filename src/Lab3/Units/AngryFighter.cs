namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class AngryFighter : Unit
{
    public AngryFighter(Health health, Power power) : base(health, power)
    {
    }

    public AngryFighter() : base(new Health(6), new Power(1))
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

    public override Unit Clone()
    {
        throw new NotImplementedException();
    }
}
