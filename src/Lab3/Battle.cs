namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Battle
{
    public Player Player1 { get; set; }

    public Player Player2 { get; set; }

    public Battle(Player player1, Player player2)
    {
        Player1 = player1;
        Player2 = player2;
    }

    public BattleResult Initiate()
    {
        Table table1 = Player1.Table.Clone();
        Table table2 = Player2.Table.Clone();
        while (table1.CountUnits() > 0 && table2.CountUnits() > 0)
        {
            if (table1.CountUnits() > 0)
            {
                if (table2.CountUnits() > 0)
                {
                    Attack(table1, table2);
                }
                else
                {
                    return new BattleResult.Victory(Player1);
                }
            }
            else
            {
                return new BattleResult.Victory(Player2);
            }

            if (table2.CountUnits() > 0)
            {
                if (table1.CountUnits() > 0)
                {
                    Attack(table2, table1);
                }
                else
                {
                    return new BattleResult.Victory(Player2);
                }
            }
            else
            {
                return new BattleResult.Victory(Player1);
            }
        }

        return new BattleResult.Draw(); // unreachable
    }

    public abstract record BattleResult
    {
        public record Draw : BattleResult;

        public record Victory(Player Winner) : BattleResult;
    }

    private void Attack(Table attacker, Table defender)
    {
        try
        {
            Units.Unit attackerUnit = attacker.GetRandomUnit();
            Units.Unit defenderUnit = defender.GetRandomUnit();
            attackerUnit.Attack(defenderUnit);
            if (defenderUnit.Health.Value == 0)
            {
                defender.RemoveUnit(defenderUnit);
            }
        }
        catch (Table.EmptyTableException)
        {
        }
    }
}
