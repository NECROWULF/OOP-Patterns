using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.FileCopyDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileCopyHandlers;

public abstract class FileCopyArgsHandler : IFileCopyArgsHandler
{
    private IFileCopyArgsHandler? _next = null;

    public virtual ChainResolveResult Apply(IEnumerator<string> iterator, FileCopyBuilder builder)
    {
        return CallNext(iterator, builder);
    }

    public IFileCopyArgsHandler AddNext(IFileCopyArgsHandler handler)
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
        FileCopyBuilder builder)
    {
        if (_next is not null && iterator.MoveNext())
        {
            return _next.Apply(iterator, builder);
        }

        return Build(builder);
    }

    protected ChainResolveResult Build(FileCopyBuilder builder)
    {
        CommandBuildResult buildResult = builder.Build();
        if (buildResult is CommandBuildResult.Success success)
        {
            return new ChainResolveResult.Success(success.Command);
        }

        return new ChainResolveResult.Failure("cannot build command");
    }
}
