namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class UndeadHorror : Unit
{
    private bool _wasReborned;

    public UndeadHorror(Health health, Power power) : base(health, power)
    {
        _wasReborned = false;
    }

    public UndeadHorror() : this(new Health(4), new Power(4))
    {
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

    public override Unit Clone()
    {
        return new UndeadHorror(
            new Health(Health),
            new Power(Power));
    }
}
