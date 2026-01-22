using Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;
using Directory = Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.Directory;
using File = Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Visitors;

public class ShowTreeVisitor : IFileSystemComponentVisitor
{
    private readonly TextWriter _writer;

    private string DirectoryLabel { get; set; }

    private string FileLabel { get; set; }

    private string PaddingLabel { get; set; }

    private int PaddingCounter { get; set; }

    private string EmptyPaddingLabel { get; set; }

    private int Depth { get; set; }

    private ShowTreeVisitor(string directoryLabel, string fileLabel, string paddingLabel, int paddingCounter, TextWriter writer, string emptyPaddingLabel, int depth)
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

    public class Builder
    {
        public Builder()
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

        public Builder WithDirectoryLabel(string directoryLabel)
        {
            DirectoryLabel = directoryLabel;
            return this;
        }

        public Builder WithFileLabel(string fileLabel)
        {
            FileLabel = fileLabel;
            return this;
        }

        public Builder WithPaddingLabel(string paddingLabel)
        {
            PaddingLabel = paddingLabel;
            return this;
        }

        public Builder WithTextWriter(TextWriter textWriter)
        {
            TextWriter = textWriter;
            return this;
        }

        public Builder WithEmptyPaddingLabel(string emptyPaddingLabel)
        {
            EmptyPaddingLabel = emptyPaddingLabel;
            return this;
        }

        public Builder WithDepth(int depth)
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
}
