using System.Collections.ObjectModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ArgParser;

public class ArgsIterator
{
    public int Index { get; private set; }

    private readonly ReadOnlyCollection<string> _args;

    public ArgsIterator(ReadOnlyCollection<string> args)
    {
        this._args = args;
        Index = 0;
    }

    public string GetValue()
    {
        return _args[Index];
    }

    public void Next()
    {
        Index++;
    }
}
