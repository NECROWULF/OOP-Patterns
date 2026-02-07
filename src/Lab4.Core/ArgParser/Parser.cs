using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ArgParser;

public static class Parser
{
    public static ICommand Parse(string[] args)
    {
        var iterator = new ArgsIterator(args.AsReadOnly());

    }
}
