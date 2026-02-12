using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileDeleteDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileDeleteHandlers;

public interface IFileDeleteArgsHandler
{
    ChainResolveResult Apply(IEnumerator<string> iterator, FileDeleteBuilder builder);

    IFileDeleteArgsHandler AddNext(IFileDeleteArgsHandler handler);
}
