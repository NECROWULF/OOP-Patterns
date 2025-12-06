using Itmo.ObjectOrientedProgramming.Lab3.Units;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Battle
{
    private readonly Player _player1;

    private readonly Player _player2;

    public Battle(Player player1, Player player2)
    {
        _player1 = player1;
        _player2 = player2;
    }

    public BattleResult Initiate()
    {
        Table attacker = _player1.Table.Clone();
        Table defender = _player2.Table.Clone();
        Player turn = _player1;
        bool possibleDraw = false;
        while (true)
        {
            AttackResult attackResult = Attack(attacker, defender);
            if (attackResult is AttackResult.AttackerNotFound)
            {
                if (possibleDraw)
                {
                    return new BattleResult.Draw();
                }
                else
                {
                    possibleDraw = true;
                }
            }
            else if (attackResult is AttackResult.DefenderNotFound)
            {
                return new BattleResult.Victory(turn);
            }
            else if (attackResult is AttackResult.Success)
            {
                possibleDraw = false;
            }

            turn = (turn == _player1) ? _player2 : _player1;
            (attacker, defender) = (defender, attacker);
        }
    }

    public abstract record BattleResult
    {
        private BattleResult()
        {
        }

        public sealed record Draw : BattleResult;

        public sealed record Victory(Player Winner) : BattleResult;
    }

    private AttackResult Attack(Table attacker, Table defender)
    {
        IUnit? attackerUnit = ChooseUnit(attacker.GetAttackerUnits());
        if (attackerUnit == null)
        {
            return new AttackResult.AttackerNotFound();
        }

        IUnit? defenderUnit = ChooseUnit(defender.GetDefenderUnits());
        if (defenderUnit == null)
        {
            return new AttackResult.DefenderNotFound();
        }

        attackerUnit.Attack(defenderUnit);

        return new AttackResult.Success();
    }

    private IUnit? ChooseUnit(ICollection<IUnit> units)
    {
        if (units.Count == 0) return null;
        int index = RandomNumberGenerator.GetInt32(0, units.Count);
        return units.ToList()[index];
    }

    private abstract record AttackResult
    {
        public sealed record Success : AttackResult;

        public sealed record AttackerNotFound : AttackResult;

        public sealed record DefenderNotFound : AttackResult;
    }
}
