using Itmo.ObjectOrientedProgramming.Lab3.Modificators;

namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public abstract class Unit
{
    public Health Health { get; protected set; }

    public Power Power { get; protected set; }

    protected Unit(Health health, Power power)
    {
        Health = health;
        Power = power;
    }

    public virtual void Attack(Unit unit)
    {
        unit.TakeDamage(Power.Value);
    }

    public virtual void TakeDamage(int damage)
    {
        Health.Decrease(damage);
    }

    public abstract Unit Clone();

    public class HealthSpell : ISpell
    {
        public void Cast(Unit unit)
        {
            unit.Health = new Health(unit.Health.Value + 5);
        }
    }

    public class PowerSpell : ISpell
    {
        public void Cast(Unit unit)
        {
            unit.Power = new Power(unit.Power.Value + 5);
        }
    }

    public class MagicMirror : ISpell
    {
        public void Cast(Unit unit)
        {
            var newPower = new Power(unit.Health.Value + 5);
            var newHealth = new Health(unit.Power.Value + 5);
            unit.Power = newPower;
            unit.Health = newHealth;
        }
    }

    public class ProtectAmulet : ISpell
    {
        public void Cast(Unit unit)
        {
            unit = new MagicShield(unit);
        }
    }
}
