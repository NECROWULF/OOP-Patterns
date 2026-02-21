using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class HealthSpell : ISpell
{
    private const int AddedValue = 5;

    public IUnit Cast(IUnit unit)
    {
        IUnit result = unit.Clone();
        result.Health = new Health(result.Health.Value + AddedValue);
        return result;
    }
}
