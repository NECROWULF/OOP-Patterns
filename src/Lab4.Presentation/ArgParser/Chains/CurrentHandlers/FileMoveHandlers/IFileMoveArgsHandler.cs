using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileMoveDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileMoveHandlers;

public interface IFileMoveArgsHandler
{
    ChainResolveResult Apply(IEnumerator<string> iterator, FileMoveBuilder builder);

    IFileMoveArgsHandler AddNext(IFileMoveArgsHandler handler);
}
