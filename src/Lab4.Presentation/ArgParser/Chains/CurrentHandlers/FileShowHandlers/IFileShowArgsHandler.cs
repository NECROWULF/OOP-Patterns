using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers;

public interface IFileShowArgsHandler
{
    ChainResolveResult Apply(IEnumerator<string> iterator, FileShowBuilder builder);

    IFileShowArgsHandler AddNext(IFileShowArgsHandler handler);
}
