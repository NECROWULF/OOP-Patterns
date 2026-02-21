using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class PowerSpell : ISpell
{
    private const int AddedValue = 5;

    public IUnit Cast(IUnit unit)
    {
        IUnit result = unit.Clone();
        result.Power = new Power(result.Power.Value + AddedValue);
        return result;
    }
}
