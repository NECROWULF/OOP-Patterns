using Itmo.ObjectOrientedProgramming.Lab3.Modificators;
using Itmo.ObjectOrientedProgramming.Lab3.Units;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests;

public class Test
{
    [Fact]
    public void InitialTest()
    {
        var builder = new UnitBuilder<MimicChest>();
        Unit unit = builder
            .ApplyModificator(new MagicShield.Factory())
            .CastSpell(new Unit.HealthSpell())
            .Build();
        Assert.True(unit.Health.Value == 6);
    }

    [Fact]
    public void BattleTest()
    {
        var builder = new UnitBuilder<MimicChest>();
        Unit unit = builder
            .ApplyModificator(new MagicShield.Factory())
            .CastSpell(new Unit.HealthSpell())
            .Build();
        var player1 = new Player();
        var player2 = new Player();
        player1.Table.AddUnit(unit);
        player2.Table.AddUnit(unit.Clone());
        var battle = new Battle(player1, player2);
        var result = battle.Initiate() as Battle.BattleResult.Victory;
        Assert.True(result?.Winner == player1);
    }
}
