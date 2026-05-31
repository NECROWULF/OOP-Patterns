using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeGotoHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers.Flags;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.TreeHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Factories;

public class TreeHandlerFactory
{
    public IHandler Create()
    {
        return new TreeHandler(
            new TreeListHandler(
                    new TreeListFlagsHandler()
                        .AddFlag(new TreeListDepthHandler()))
                .AddNext(new TreeGotoHandler(new TreeGotoPathHandler()
                    .AddNext(new TreeGotoTerminationHandler()))));
    }
}
