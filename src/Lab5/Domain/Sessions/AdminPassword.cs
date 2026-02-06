namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Sessions;

public record AdminPassword(string Password)
{
    private static readonly LinkedList<AdminPassword> _passwords = [];

    public static void AddPassword(AdminPassword password)
    {
        _passwords.AddLast(password);
    }

    public bool CheckPassword()
    {
        return _passwords.Contains(this);
    }
}
