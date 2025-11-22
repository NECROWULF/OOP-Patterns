using Itmo.ObjectOrientedProgramming.Lab3.Units;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Table
{
    public int TableLimit { get; private set; } = 7;

    public Table()
    {
        Units = new List<Unit>();
    }

    private List<Unit> Units { get; init; }

    public void AddUnit(Unit unit)
    {
        if (Units.Count >= TableLimit)
        {
            throw new TableLimitException();
        }

        Units.Add(unit);
    }

    public Table Clone()
    {
        var result = new Table();
        foreach (Unit unit in Units)
        {
            result.AddUnit(unit.Clone());
        }

        return result;
    }

    public void RemoveUnit(Unit unit) // by link
    {
        Units.Remove(unit);
    }

    public Unit GetRandomUnit()
    {
        if (Units.Count == 0)
        {
            throw new EmptyTableException();
        }

        byte[] indexBytes = new byte[4];
        RandomNumberGenerator.Fill(indexBytes);
        int index = BitConverter.ToInt32(indexBytes);

        index = Math.Abs(index) % Units.Count;

        return Units[index];
    }

    public int CountUnits() => Units.Count;

    public class TableLimitException : Exception;

    public class EmptyTableException : Exception;
}
