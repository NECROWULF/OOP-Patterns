using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.Flags;

public interface IFileShowFlagHandler
{
    IFileShowFlagHandler AddNext(IFileShowFlagHandler handler);

    FlagParsingResult ParseFlag(IEnumerator<string> iterator, FileShowBuilder builder);
}
