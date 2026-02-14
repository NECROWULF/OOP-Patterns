namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ConnectDirectory.ConnectFactories.ConnectFactoryCreations;

public class LocalConnectFactoryCreationHandler : ConnectFactoryCreationHandler
{
    private const string ExpectedString = "local";

    protected override bool CheckString(string arg)
    {
        return arg == ExpectedString;
    }

    protected override IConnectFactory? CreateFactory()
    {
        return new LocalConnectFactory();
    }
}
