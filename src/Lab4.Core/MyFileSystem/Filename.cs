namespace Itmo.ObjectOrientedProgramming.Lab4.Core.MyFileSystem;

public record Filename(string Value)
{
    public Filename CreateNextName()
    {
        int openBrace = Value.LastIndexOf('(');
        int closeBrace = Value.LastIndexOf(')');
        try
        {
            return new Filename(
                Value.Substring(0, openBrace + 1) +
                (int.Parse(Value.Substring(openBrace + 1, closeBrace - openBrace - 1)) + 1)
                + Value.Substring(closeBrace));
        }
        catch (Exception)
        {
            try
            {
                return new Filename(Value.Split(".")[0] + "(1)." + Value.Split(".")[1]);
            }
            catch (IndexOutOfRangeException)
            {
                return new Filename(Value + "(1)");
            }
        }
    }

    public Filename Copy()
    {
        return new Filename(Value);
    }
}
