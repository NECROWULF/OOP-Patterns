using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers;

public abstract class TreeListArgsHandler : ITreeListArgsHandler
{
    private ITreeListArgsHandler? _next = null;

    public virtual ChainResolveResult Apply(IEnumerator<string> iterator, TreeListBuilder builder)
    {
        return CallNext(iterator, builder);
    }

    public ITreeListArgsHandler AddNext(ITreeListArgsHandler handler)
    {
        if (_next is null)
        {
            _next = handler;
        }
        else
        {
            _next.AddNext(handler);
        }

        return this;
    }

    protected virtual ChainResolveResult CallNext(
        IEnumerator<string> iterator,
        TreeListBuilder builder)
    {
        if (_next is not null && iterator.MoveNext())
        {
            return _next.Apply(iterator, builder);
        }

        return Build(builder);
    }

    protected ChainResolveResult Build(TreeListBuilder builder)
    {
        CommandBuildResult buildResult = builder.Build();
        if (buildResult is CommandBuildResult.Success success)
        {
            return new ChainResolveResult.Success(success.Command);
        }

        return new ChainResolveResult.Failure("cannot build command");
    }
}
