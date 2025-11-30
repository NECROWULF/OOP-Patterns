namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public abstract class Unit : IUnit
{
    public Health Health { get; set; }

    public Power Power { get; set; }

    protected Unit(Health health, Power power)
    {
        Health = health;
        Power = power;
    }

    public virtual void Attack(IUnit unit)
    {
        unit.TakeDamage(Power.Value);
    }

    public virtual void TakeDamage(int damage)
    {
        Health.Decrease(damage);
    }

    public abstract IUnit Clone();
}
