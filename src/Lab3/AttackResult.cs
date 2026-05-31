namespace Itmo.ObjectOrientedProgramming.Lab3;

public abstract record AttackResult
{
    public sealed record Success : AttackResult;

    public sealed record AttackerNotFound : AttackResult;

    public sealed record DefenderNotFound : AttackResult;
}
