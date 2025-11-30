using Itmo.ObjectOrientedProgramming.Lab3.Modificators;

namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public sealed class AmuletMaster : Unit
{
    private sealed class NakedAmuletMaster : Unit
    {
        public NakedAmuletMaster(Health health, Power power) : base(health, power)
        {
        }

        public override Unit Clone()
        {
            return new NakedAmuletMaster(
                new Health(Health),
                new Power(Power));
        }
    }

    private readonly Unit _thisUnit;

    public AmuletMaster(Health health, Power power) : base(health, power)
    {
        _thisUnit = new MagicShield(new AttackMaster(new NakedAmuletMaster(health, power)));
    }

    public override Unit Clone()
    {
        return new AmuletMaster(
            new Health(Health),
            new Power(Power));
    }

    public override void Attack(IUnit unit)
    {
        _thisUnit.Attack(unit);
    }

    public override void TakeDamage(int damage)
    {
        _thisUnit.TakeDamage(damage);
    }
}
