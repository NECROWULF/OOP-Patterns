using Itmo.ObjectOrientedProgramming.Lab3.Modificators;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class Test
{
    [Fact]
    public void InitialTest()
    {
        IUnit unit = new MimicChest.Director()
            .Direct(new MimicChest.Builder())
            .ApplyModificator(new MagicShield.Factory())
            .Build();

        Assert.NotNull(unit);
    }

    [Fact]
    public void BattleTest()
    {
        var director = new MimicChest.Director();
        IUnit unit = director.Direct(new MimicChest.Builder()).Build();

        var player1 = new Player();
        var player2 = new Player();
        player1.Table.AddUnit(unit);
        player1.Table.ApplySpell(unit, new HealthSpell());
        player2.Table.AddUnit(unit.Clone());
        var battle = new Battle(player1, player2);
        var result = battle.Initiate() as BattleResult.Victory;
        Assert.NotNull(result);
        Assert.Equal(result.Winner, player1);
    }
}
