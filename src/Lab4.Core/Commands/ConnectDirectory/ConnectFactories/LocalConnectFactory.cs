namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory.ConnectFactories;

public class LocalConnectFactory : IConnectFactory
{
    public Connect CreateConnect(string path)
    {
        return new LocalConnect(path);
    }
}
