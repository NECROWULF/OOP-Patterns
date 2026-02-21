using Itmo.ObjectOrientedProgramming.Lab3.Units;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3;

public class Battle
{
    private readonly Player _playerOne;

    private readonly Player _playerTwo;

    public Battle(Player playerOne, Player playerTwo)
    {
        _playerOne = playerOne;
        _playerTwo = playerTwo;
    }

    public BattleResult Initiate()
    {
        Table attacker = _playerOne.Table.Clone();
        Table defender = _playerTwo.Table.Clone();
        Player turnPlayer = _playerOne;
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
                return new BattleResult.Victory(turnPlayer);
            }
            else if (attackResult is AttackResult.Success)
            {
                possibleDraw = false;
            }

            turnPlayer = (turnPlayer == _playerOne) ? _playerTwo : _playerOne;
            (attacker, defender) = (defender, attacker);
        }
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

    private IUnit? ChooseUnit(IReadOnlyList<IUnit> units)
    {
        if (units.Count == 0) return null;
        int index = RandomNumberGenerator.GetInt32(0, units.Count);
        return units[index];
    }
}
