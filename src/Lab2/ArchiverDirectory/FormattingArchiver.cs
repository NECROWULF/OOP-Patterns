using Itmo.ObjectOrientedProgramming.Lab2.FormatterDirectory;
using Itmo.ObjectOrientedProgramming.Lab2.MessageDirectory;

namespace Itmo.ObjectOrientedProgramming.Lab2.ArchiverDirectory;

public class FormattingArchiver : IArchiver
{
    private readonly IFormatter _formatter;

    public FormattingArchiver(IFormatter formatter)
    {
        _formatter = formatter;
    }

    public void SaveMessage(Message message)
    {
        _formatter
            .WriteLine(message.Header)
            .WriteLine(message.Body);
    }
}
