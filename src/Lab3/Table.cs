using Itmo.ObjectOrientedProgramming.Lab3.Units;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Table
{
    public int TableLimit { get; private set; } = 7;

    public Table()
    {
        _units = new List<IUnit>();
    }

    private readonly List<IUnit> _units;

    public void AddUnit(IUnit unit)
    {
        if (_units.Count >= TableLimit)
        {
            throw new TableLimitException();
        }

        _units.Add(unit);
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

    public void RemoveUnit(IUnit unit) // by link
    {
        _units.Remove(unit);
    }

    public IUnit? GetAttackerUnit()
    {
        return GetRandomUnit();
    }

    public IUnit? GetDefenderUnit()
    {

    }

    private int GetRandomUnitIndex()
    {
        byte[] indexBytes = new byte[4];
        RandomNumberGenerator.Fill(indexBytes);
        int index = BitConverter.ToInt32(indexBytes);

        index = Math.Abs(index) % _units.Count;

        return index;
    }

    public int CountUnits => _units.Count;

    public class TableLimitException : Exception;
}
