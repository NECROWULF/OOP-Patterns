namespace Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Visitors;

public class ShowTreeVisitor : IFileSystemComponentVisitor
{
    private readonly TextWriter _writer;

    private string DirectoryLabel { get; set; }

    private string FileLabel { get; set; }

    private string PaddingLabel { get; set; }

    private int PaddingCounter { get; set; }

    private string EmptyPaddingLabel { get; set; }

    private int Depth { get; set; }

    public ShowTreeVisitor(string directoryLabel, string fileLabel, string paddingLabel, int paddingCounter, TextWriter writer, string emptyPaddingLabel, int depth)
    {
        DirectoryLabel = directoryLabel;
        FileLabel = fileLabel;
        PaddingLabel = paddingLabel;
        PaddingCounter = paddingCounter;
        this._writer = writer;
        EmptyPaddingLabel = emptyPaddingLabel;
        Depth = depth;
    }

    public void Visit(File file)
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
        _writer.WriteLine(file.Name.Value);
    }

    public void Visit(Directory directory)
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
        _writer.WriteLine(directory.Name.Value);
        ShowTreeVisitor nextVisitor = CreateNextVisitor();

        foreach (IFileSystemComponent fileSystemComponent in directory.FileSystemComponents)
        {
            fileSystemComponent.Accept(nextVisitor);
        }
    }

    private ShowTreeVisitor CreateNextVisitor()
    {
        return new ShowTreeVisitor(
            DirectoryLabel,
            FileLabel,
            PaddingLabel,
            PaddingCounter + 1,
            _writer,
            EmptyPaddingLabel,
            Depth - 1);
    }
}
