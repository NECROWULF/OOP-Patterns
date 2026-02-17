namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ArgParser.Chains.CurrentHandlers.FileShowHandlers.TextWriterHandler;

public abstract class WriterHandler : IWriterHandler
{
    private readonly string _expectedString;

    private IWriterHandler? _next = null;

    protected WriterHandler(string expectedString)
    {
        _expectedString = expectedString;
    }

    public TextWriter? Apply(string name)
    {
        if (name == _expectedString)
        {
            return CreateTextWriter();
        }
        else
        {
            return _next?.Apply(name) ?? null;
        }
    }

    public IWriterHandler AddNext(IWriterHandler handler)
    {
        if (_next == null)
        {
            _next = handler;
        }
        else
        {
            _next.AddNext(handler);
        }

        return this;
    }

    protected abstract TextWriter CreateTextWriter();
}
