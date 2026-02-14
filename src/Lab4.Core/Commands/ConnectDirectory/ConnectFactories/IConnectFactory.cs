namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory.ConnectFactories;

public interface IConnectFactory
{
    Connect CreateConnect(string path);
}
