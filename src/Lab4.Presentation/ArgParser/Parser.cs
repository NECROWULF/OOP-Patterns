using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Factories;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser;

public class Parser
{
    public static Parser CreateBasicParser()
    {
        var connectHandlerFactory = new ConnectHandlerFactory();
        IHandler connectHandler = connectHandlerFactory.Create();

        var disconnectHandlerFactory = new DisconnectHandlerFactory();
        IHandler disconnectHandler = disconnectHandlerFactory.Create();

        var treeHandlerFactory = new TreeHandlerFactory();
        IHandler treeHandler = treeHandlerFactory.Create();

        var fileHandlerFactory = new FileHandlerFactory();
        IHandler fileHandler = fileHandlerFactory.Create();

        return new Parser(connectHandler
            .AddNext(disconnectHandler)
            .AddNext(treeHandler)
            .AddNext(fileHandler));
    }

    private readonly IHandler _handler;

    public Parser(IHandler handler)
    {
        _handler = handler;
    }

    public ICommand Parse(string args)
    {
        IEnumerator<string> iterator = args
            .Split()
            .AsEnumerable()
            .GetEnumerator();

        if (iterator.MoveNext() is false)
        {
            return new InvalidArgs();
        }

        ChainResolveResult result = _handler.Apply(iterator);
        if (result is ChainResolveResult.Success success)
        {
            return success.Command;
        }

        return new InvalidArgs();
    }
}
