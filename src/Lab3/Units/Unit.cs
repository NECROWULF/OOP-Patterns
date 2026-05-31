namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public class Unit : IUnit
{
    public Health Health { get; set; }

    public Power Power { get; set; }

    public Unit(Health health, Power power)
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
        Health = Health.Decrease(damage);
    }

    public virtual IUnit Clone()
    {
        return new Unit(Health.Clone(), Power.Clone());
    }
}
