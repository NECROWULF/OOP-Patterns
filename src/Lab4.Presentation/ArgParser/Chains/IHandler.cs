namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains;

public interface IHandler
{
    IHandler AddNext(IHandler handler);

    ChainResolveResult Apply(IEnumerator<string> iterator);
}
