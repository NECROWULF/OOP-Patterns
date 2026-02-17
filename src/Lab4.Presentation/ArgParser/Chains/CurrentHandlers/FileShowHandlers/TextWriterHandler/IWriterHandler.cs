namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.TextWriterHandler;

public interface IWriterHandler
{
    TextWriter? Apply(string name);

    IWriterHandler AddNext(IWriterHandler handler);
}
