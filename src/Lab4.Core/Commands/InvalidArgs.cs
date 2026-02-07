using Itmo.ObjectOrientedProgramming.Lab4.Core.ArgParser;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

public class InvalidArgs : ICommand
{
    public void Resolve(ArgsIterator argsIterator)
    {
        Console.WriteLine("Invalid args");
    }
}
