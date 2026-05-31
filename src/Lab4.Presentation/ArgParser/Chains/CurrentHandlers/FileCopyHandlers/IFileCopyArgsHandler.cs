using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileCopyHandlers;

public interface IFileCopyArgsHandler
{
    ChainResolveResult Apply(IEnumerator<string> iterator, FileCopyBuilder builder);

    IFileCopyArgsHandler AddNext(IFileCopyArgsHandler handler);
}
