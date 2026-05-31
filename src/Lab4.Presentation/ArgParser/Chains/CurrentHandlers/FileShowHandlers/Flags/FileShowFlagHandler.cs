using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.Flags;

public abstract class FileShowFlagHandler : IFileShowFlagHandler
{
    private IFileShowFlagHandler? _next = null;

    public IFileShowFlagHandler AddNext(IFileShowFlagHandler handler)
    {
        if (_next == null)
        {
            _next = handler;
        }
        else
        {
            _next.AddNext(handler);
        }

        return this;
    }

    public FlagParsingResult ParseFlag(IEnumerator<string> iterator, FileShowBuilder builder)
    {
        if (CheckString(iterator))
        {
            return Resolve(iterator, builder);
        }

        if (_next == null)
        {
            return new FlagParsingResult.Failure("Flag doesn't exist");
        }

        return _next.ParseFlag(iterator, builder);
    }

    protected abstract bool CheckString(IEnumerator<string> iterator);

    protected abstract FlagParsingResult Resolve(IEnumerator<string> iterator, FileShowBuilder builder);
}
