using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class PowerSpell : ISpell
{
    public IUnit Cast(IUnit unit)
    {
        IUnit result = unit.Clone();
        result.Power = new Power(result.Power.Value + 5);
        return result;
    }
}
