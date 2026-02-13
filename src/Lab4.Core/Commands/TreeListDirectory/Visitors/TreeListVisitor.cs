namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.TreeListDirectory.Visitors;

public class TreeListVisitor : IFileSystemComponentVisitor
{
    private readonly TextWriter _writer;

    private string DirectoryLabel { get; set; }

    private string FileLabel { get; set; }

    private string PaddingLabel { get; set; }

    private int PaddingCounter { get; set; }

    private string EmptyPaddingLabel { get; set; }

    private int Depth { get; set; }

    public TreeListVisitor(string directoryLabel, string fileLabel, string paddingLabel, int paddingCounter, TextWriter writer, string emptyPaddingLabel, int depth)
    {
        DirectoryLabel = directoryLabel;
        FileLabel = fileLabel;
        PaddingLabel = paddingLabel;
        PaddingCounter = paddingCounter;
        _writer = writer;
        EmptyPaddingLabel = emptyPaddingLabel;
        Depth = depth;
    }

    public void Visit(FileFileSystemComponent component)
    {
        if (Depth < 0) return;
        for (int i = 0; i < PaddingCounter - 1; i++)
        {
            _writer.Write(EmptyPaddingLabel);
        }

        if (PaddingCounter > 0)
        {
            _writer.Write(PaddingLabel);
        }

        _writer.Write(FileLabel);
        _writer.WriteLine(component.Name);
    }

    public void Visit(DirectoryFileSystemComponent component)
    {
        if (Depth < 0) return;
        for (int i = 0; i < PaddingCounter - 1; i++)
        {
            _writer.Write(EmptyPaddingLabel);
        }

        if (PaddingCounter > 0)
        {
            _writer.Write(PaddingLabel);
        }

        _writer.Write(DirectoryLabel);
        _writer.WriteLine(component.Name);
        TreeListVisitor nextVisitor = CreateNextVisitor();

        foreach (IFileSystemComponent fileSystemComponent in component.EnumerateEntries())
        {
            fileSystemComponent.Accept(nextVisitor);
        }
    }

    private TreeListVisitor CreateNextVisitor()
    {
        return new TreeListVisitor(
            DirectoryLabel,
            FileLabel,
            PaddingLabel,
            PaddingCounter + 1,
            _writer,
            EmptyPaddingLabel,
            Depth - 1);
    }
}
