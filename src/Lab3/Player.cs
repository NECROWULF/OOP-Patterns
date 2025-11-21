namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Player
{
    public Player()
    {
        Table = new Table();
    }

    public Table Table { get; private set; }
}
