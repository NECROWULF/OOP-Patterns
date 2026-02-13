using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers.Flags;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.ConnectHandlers;

public class ConnectFlagsHandler : ConnectArgsHandler
{
    private IConnectFlagHandler? _flags = null;

    public override ChainResolveResult Apply(IEnumerator<string> iterator, ConnectBuilder builder)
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

    public ConnectFlagsHandler AddFlag(IConnectFlagHandler flag)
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
