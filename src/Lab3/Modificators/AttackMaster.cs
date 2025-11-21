using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modificators;

public class AttackMaster : Unit
{
    public AttackMaster(Unit unit) : base(unit.Health, unit.Power)
    {
        Unit = unit;
    }

    private Unit Unit { get; set; }

    public override void Attack(Unit unit)
    {
        Unit.Attack(unit);
        if (unit.Health.Value > 0)
        {
            Unit.Attack(unit);
        }
    }

    public override Unit Clone()
    {
        return new AttackMaster(Unit.Clone());
    }

    public class Factory : IModificatorFactory<AttackMaster>
    {
        public Unit Create(Unit unit)
        {
            return new AttackMaster(unit);
        }
    }
}
