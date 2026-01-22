using Itmo.ObjectOrientedProgramming.Lab4.Core.CommandResolver.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.CommandResolver;

public class Parser
{
    public ICommand Parse(string argstring)
    {
        List<string> args = argstring.Split().ToList();
        ICommand result = new InvalidArgs();

        return result;
    }
}
