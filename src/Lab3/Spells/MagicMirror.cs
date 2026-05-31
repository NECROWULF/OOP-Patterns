using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicMirror : ISpell
{
    public IUnit Cast(IUnit unit)
    {
        IUnit result = unit.Clone();
        (result.Health, result.Power) = (new Health(result.Power.Value), new Power(result.Health.Value));
        return result;
    }
}
