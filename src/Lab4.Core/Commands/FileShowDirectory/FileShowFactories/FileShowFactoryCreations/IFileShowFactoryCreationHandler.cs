namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileShowDirectory.FileShowFactories.FileShowFactoryCreations;

public interface IFileShowFactoryCreationHandler
{
    IFileShowFactory? Apply(string name);

    IFileShowFactoryCreationHandler AddNext(IFileShowFactoryCreationHandler handler);
}
