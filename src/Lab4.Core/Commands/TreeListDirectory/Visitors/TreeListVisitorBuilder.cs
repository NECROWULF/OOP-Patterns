namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory.Visitors;

public class TreeListVisitorBuilder
{
    public TreeListVisitorBuilder()
    {
        DirectoryLabel = "+";
        TextWriter = Console.Out;
        FileLabel = "*";
        PaddingLabel = "└---";
        EmptyPaddingLabel = "    ";
        Depth = 1;
    }

    private TextWriter TextWriter { get; set; }

    private string DirectoryLabel { get; set; }

    private string FileLabel { get; set; }

    private string PaddingLabel { get; set; }

    private string EmptyPaddingLabel { get; set; }

    private int Depth { get; set; }

    public TreeListVisitorBuilder WithDirectoryLabel(string directoryLabel)
    {
        DirectoryLabel = directoryLabel;
        return this;
    }

    public TreeListVisitorBuilder WithFileLabel(string fileLabel)
    {
        FileLabel = fileLabel;
        return this;
    }

    public TreeListVisitorBuilder WithPaddingLabel(string paddingLabel)
    {
        PaddingLabel = paddingLabel;
        return this;
    }

    public TreeListVisitorBuilder WithTextWriter(TextWriter textWriter)
    {
        TextWriter = textWriter;
        return this;
    }

    public TreeListVisitorBuilder WithEmptyPaddingLabel(string emptyPaddingLabel)
    {
        EmptyPaddingLabel = emptyPaddingLabel;
        return this;
    }

    public TreeListVisitorBuilder WithDepth(int depth)
    {
        Depth = depth;
        return this;
    }

    public TreeListVisitor Build()
    {
        return new TreeListVisitor(
            DirectoryLabel,
            FileLabel,
            PaddingLabel,
            0,
            TextWriter,
            EmptyPaddingLabel,
            Depth);
    }
}
