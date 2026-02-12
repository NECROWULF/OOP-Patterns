namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

public class TreeListBuilder
{
    private TreeListDepth? _depth = null;

    public TreeListBuilder WithDepth(TreeListDepth depth)
    {
        _depth = depth;
        return this;
    }

    public CommandBuildResult Build()
    {
        if (_depth is null)
        {
            return new CommandBuildResult.Failure("some arguments are missing");
        }

        return new CommandBuildResult.Success(new TreeList(_depth));
    }
}
