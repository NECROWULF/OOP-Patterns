using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.Flags;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers;

public class FileShowFlagsHandler : FileShowArgsHandler
{
    private IFileShowFlagHandler? _flags = null;

    public override ChainResolveResult Apply(IEnumerator<string> iterator, FileShowBuilder builder)
    {
        if (_flags == null)
        {
            throw new NullReferenceException("Flag doesn't exist");
        }

        do
        {
            FlagParsingResult flagParsingResult = _flags.ParseFlag(iterator, builder);
            if (flagParsingResult is FlagParsingResult.Failure failure)
            {
                return new ChainResolveResult.Failure(failure.Message);
            }
        }
        while (iterator.MoveNext());

        return Build(builder);
    }

    public FileShowFlagsHandler AddFlag(IFileShowFlagHandler flag)
    {
        if (_flags == null)
        {
            _flags = flag;
        }
        else
        {
            _flags.AddNext(flag);
        }

        return this;
    }
}
