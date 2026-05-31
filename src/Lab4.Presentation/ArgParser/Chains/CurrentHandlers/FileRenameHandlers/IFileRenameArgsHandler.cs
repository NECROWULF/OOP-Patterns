using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileRenameHandlers;

public interface IFileRenameArgsHandler
{
    ChainResolveResult Apply(IEnumerator<string> iterator, FileRenameBuilder builder);

    IFileRenameArgsHandler AddNext(IFileRenameArgsHandler handler);
}
