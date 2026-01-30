namespace Itmo.ObjectOrientedProgramming.Lab2.UserDirectory;

public class UserID
{
    private static int nextIdValue = 0;

    public int Value { get; init; }

    public UserID()
    {
        Value = nextIdValue++;
    }
}
