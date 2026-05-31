using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers.Flags;

public abstract class ConnectFlagHandler : IConnectFlagHandler
{
    private IConnectFlagHandler? _next = null;

    public IConnectFlagHandler AddNext(IConnectFlagHandler handler)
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

    public FlagParsingResult ParseFlag(IEnumerator<string> iterator, ConnectBuilder builder)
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

    protected abstract FlagParsingResult Resolve(IEnumerator<string> iterator, ConnectBuilder builder);
}
