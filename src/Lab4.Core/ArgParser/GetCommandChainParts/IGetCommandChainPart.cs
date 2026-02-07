using System.Windows.Input;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.ArgParser.GetCommandChainParts;

public interface IGetCommandChainPart
{
    ICommand Resolve(ArgsIterator argsIterator);
}
