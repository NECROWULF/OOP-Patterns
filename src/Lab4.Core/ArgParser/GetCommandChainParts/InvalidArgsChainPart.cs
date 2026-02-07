using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ArgParser.GetCommandChainParts;

public class InvalidArgsChainPart : IGetCommandChainPart
{
    public ICommand Resolve(ArgsIterator argsIterator)
    {
        return new InvalidArgs();
    }
}
