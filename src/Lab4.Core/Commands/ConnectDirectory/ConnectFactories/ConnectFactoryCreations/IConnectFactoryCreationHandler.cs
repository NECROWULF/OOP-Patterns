namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory.ConnectFactories.ConnectFactoryCreations;

public interface IConnectFactoryCreationHandler
{
    IConnectFactory? Apply(string name);

    IConnectFactoryCreationHandler AddNext(IConnectFactoryCreationHandler handler);
}
