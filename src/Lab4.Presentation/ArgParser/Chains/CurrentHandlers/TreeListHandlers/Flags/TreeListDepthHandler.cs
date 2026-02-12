using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.TreeListHandlers.Flags;

public class TreeListDepthHandler : TreeListFlagHandler
{
    protected override bool CheckString(IEnumerator<string> iterator)
    {
        return iterator.Current == "-d";
    }

    protected override FlagParsingResult Resolve(IEnumerator<string> iterator, TreeListBuilder builder)
    {
        if (iterator.MoveNext() is false)
        {
            return new FlagParsingResult.Failure("Flag value is missing");
        }

        if (int.TryParse(iterator.Current, out int depthValue))
        {
            if (depthValue < TreeListDepth.MinimalDepth)
            {
                return new FlagParsingResult.Failure("Depth value is invalid");
            }

            builder.WithDepth(new TreeListDepth(depthValue));
            return new FlagParsingResult.Success();
        }

        return new FlagParsingResult.Failure("Flag value is invalid");
    }
}
