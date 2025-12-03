namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystem;

public record Filename(string Name)
{
    public Filename CreateCopyName()
    {
        int openBrace = Name.LastIndexOf('(');
        int closeBrace = Name.LastIndexOf(')');
        try
        {
            return new Filename(
                Name.Substring(0, openBrace + 1) +
                (int.Parse(Name.Substring(openBrace + 1, closeBrace - openBrace - 1)) + 1)
                + Name.Substring(closeBrace));
        }
        catch (Exception)
        {
            try
            {
                return new Filename(Name.Split(".")[0] + "(1)." + Name.Split(".")[1]);
            }
            catch (IndexOutOfRangeException)
            {
                return new Filename(Name + "(1)");
            }
        }
    }
}
