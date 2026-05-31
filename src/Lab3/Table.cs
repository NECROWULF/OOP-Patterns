using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Units;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Table
{
    public int TableLimit { get; private set; } = 7;

    public Table()
    {
        _units = new List<IUnit>();
    }

    private readonly List<IUnit> _units;

    public IReadOnlyCollection<IUnit> Units => _units.AsReadOnly();

    public IReadOnlyList<IUnit> GetAttackerUnits()
    {
        var result = new List<IUnit>();
        foreach (IUnit unit in _units)
        {
            if (unit.Health.Value > 0 && unit.Power.Value > 0)
            {
                result.Add(unit);
            }
        }

        return result;
    }

    public IReadOnlyList<IUnit> GetDefenderUnits()
    {
        var result = new List<IUnit>();
        foreach (IUnit unit in _units)
        {
            if (unit.Health.Value > 0)
            {
                result.Add(unit);
            }
        }

        return result;
    }

    public AddUnitToTableResult AddUnit(IUnit unit)
    {
        if (_units.Count >= TableLimit)
        {
            return new AddUnitToTableResult.TooLargeTable();
        }

        _units.Add(unit);
        return new AddUnitToTableResult.Success();
    }

    public Table Clone()
    {
        var result = new Table();
        foreach (IUnit unit in _units)
        {
            result.AddUnit(unit.Clone());
        }

        return result;
    }

    public ApplySpellResult ApplySpell(IUnit unit, ISpell spell)
    {
        int index = _units.IndexOf(unit);
        if (index == -1)
        {
            return new ApplySpellResult.UnitIsntFound();
        }

        _units[index] = spell.Cast(unit);

        return new ApplySpellResult.Success();
    }
}
