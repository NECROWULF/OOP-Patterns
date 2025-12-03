namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public interface IFileSystemComponent
{
    Filename Name { get; set; }

    Directory Location { get; }

    void Delete();

    void Move(Directory destination);

    void Show();

    IFileSystemComponent Copy(Directory destination);

    // todo Консольный механизм взаимодействия с приложением
    // todo Реализация операций для локальной файловой системы
}
