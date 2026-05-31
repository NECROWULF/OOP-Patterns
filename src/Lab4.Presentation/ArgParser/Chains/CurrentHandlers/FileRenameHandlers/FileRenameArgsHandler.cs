using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileRenameDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileRenameHandlers;

public abstract class FileRenameArgsHandler : IFileRenameArgsHandler
{
    private IFileRenameArgsHandler? _next = null;

    public virtual ChainResolveResult Apply(IEnumerator<string> iterator, FileRenameBuilder builder)
    {
        return CallNext(iterator, builder);
    }

    public IFileRenameArgsHandler AddNext(IFileRenameArgsHandler handler)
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
        FileRenameBuilder builder)
    {
        if (_next is not null && iterator.MoveNext())
        {
            return _next.Apply(iterator, builder);
        }

        return Build(builder);
    }

    protected ChainResolveResult Build(FileRenameBuilder builder)
    {
        CommandBuildResult buildResult = builder.Build();
        if (buildResult is CommandBuildResult.Success success)
        {
            return new ChainResolveResult.Success(success.Command);
        }

        return new ChainResolveResult.Failure("cannot build command");
    }
}
