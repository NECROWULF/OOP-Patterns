using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers.Flags;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Factories;

public class ConnectHandlerFactory
{
    public IHandler Create()
    {
        return new ConnectHandler(
            new ConnectPathHandler()
                .AddNext(new ConnectFlagsHandler()
                    .AddFlag(new ConnectModeHandler())));
    }
}
