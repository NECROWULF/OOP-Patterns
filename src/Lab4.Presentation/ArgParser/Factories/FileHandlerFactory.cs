using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileCopyHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileDeleteHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileMoveHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileRenameHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.Flags;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers.FileHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Factories;

public class FileHandlerFactory
{
    public IHandler Create()
    {
        return new FileHandler(
            new FileCopyHandler(
                    new FileCopySoursePathHandler()
                        .AddNext(new FileCopyDestinationPathHandler())
                        .AddNext(new FileCopyTerminationHandler()))
                .AddNext(new FileDeleteHandler(
                    new FileDeletePathHandler()
                        .AddNext(new FileDeleteTerminationHandler())))
                .AddNext(new FileMoveHandler(
                    new FileMoveSoursePathHandler()
                        .AddNext(new FileMoveDestinationPathHandler())
                        .AddNext(new FileMoveTerminationHandler())))
                .AddNext(new FileRenameHandler(
                    new FileRenamePathHandler()
                        .AddNext(new FileRenameNameHandler())
                        .AddNext(new FileRenameTerminationHandler())))
                .AddNext(new FileShowHandler(
                    new FileShowPathHandler()
                        .AddNext(new FileShowFlagsHandler()
                            .AddFlag(new FileShowModeHandler())))));
    }
}
