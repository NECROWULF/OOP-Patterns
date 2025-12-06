using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class HealthSpell : ISpell
{
    public IUnit Cast(IUnit unit)
    {
        IUnit result = unit.Clone();
        result.Health = new Health(result.Health.Value + 5);
        return result;
    }
}
