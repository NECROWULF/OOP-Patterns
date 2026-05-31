using Itmo.ObjectOrientedProgramming.Lab3.Modificators;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicShieldSpell : ISpell
{
    public IUnit Cast(IUnit unit)
    {
        return new MagicShield(unit.Clone());
    }
}
