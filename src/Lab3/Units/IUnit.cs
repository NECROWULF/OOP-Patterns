namespace Itmo.ObjectOrientedProgramming.Lab3.Units;

public interface IUnit
{
    void Attack(IUnit unit);

    void TakeDamage(int damage);

    Health Health { get; set; }

    Power Power { get; set; }

    IUnit Clone();
}
