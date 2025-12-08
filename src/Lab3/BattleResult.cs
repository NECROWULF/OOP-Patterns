namespace Itmo.ObjectOrientedProgramming.Lab3;

public abstract record BattleResult
{
    private BattleResult()
    {
    }

    public sealed record Draw : BattleResult;

    public sealed record Victory(Player Winner) : BattleResult;
}
