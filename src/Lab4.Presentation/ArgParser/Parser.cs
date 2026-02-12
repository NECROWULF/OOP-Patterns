using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser;

public static class Parser
{
    public static ICommand Parse(string args)
    {
        IEnumerator<string> iterator = args
            .Split()
            .AsEnumerable()
            .GetEnumerator();
        IHandler chain = new ConnectHandler()
            .AddNext(new DisconnectHandler())
            .AddNext(new TreeHandler())
            .AddNext(new FileHandler());

        if (iterator.MoveNext() is false)
        {
            return new InvalidArgs();
        }

        ChainResolveResult result = chain.Apply(iterator);
        if (result is ChainResolveResult.Success success)
        {
            return success.Command;
        }

        return new InvalidArgs();
    }
}
