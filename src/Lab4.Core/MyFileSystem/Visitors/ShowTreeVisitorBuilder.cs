namespace Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Visitors;

public class ShowTreeVisitorBuilder
{
    public ShowTreeVisitorBuilder()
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

    public ShowTreeVisitorBuilder WithDirectoryLabel(string directoryLabel)
    {
        DirectoryLabel = directoryLabel;
        return this;
    }

    public ShowTreeVisitorBuilder WithFileLabel(string fileLabel)
    {
        FileLabel = fileLabel;
        return this;
    }

    public ShowTreeVisitorBuilder WithPaddingLabel(string paddingLabel)
    {
        PaddingLabel = paddingLabel;
        return this;
    }

    public ShowTreeVisitorBuilder WithTextWriter(TextWriter textWriter)
    {
        TextWriter = textWriter;
        return this;
    }

    public ShowTreeVisitorBuilder WithEmptyPaddingLabel(string emptyPaddingLabel)
    {
        EmptyPaddingLabel = emptyPaddingLabel;
        return this;
    }

    public ShowTreeVisitorBuilder WithDepth(int depth)
    {
        Depth = depth;
        return this;
    }

    public ShowTreeVisitor Build()
    {
        return new ShowTreeVisitor(
            DirectoryLabel,
            FileLabel,
            PaddingLabel,
            0,
            TextWriter,
            EmptyPaddingLabel,
            Depth);
    }
}
