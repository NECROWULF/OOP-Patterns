using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public interface ISpell
{
    IUnit Cast(IUnit unit);
}
