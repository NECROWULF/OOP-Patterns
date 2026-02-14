namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory.FileShowFactories.FileShowFactoryCreations;

public class ConsoleFileShowFactoryCreationHandler : FileShowFactoryCreationHandler
{
    private const string ExpectedString = "console";

    protected override bool CheckString(string arg)
    {
        return arg == ExpectedString;
    }

    protected override IFileShowFactory? CreateFactory()
    {
        return new ConsoleFileShowFactory();
    }
}
