using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.Handlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Factories;

public class DisconnectHandlerFactory
{
    public IHandler Create()
    {
        return new DisconnectHandler();
    }
}
