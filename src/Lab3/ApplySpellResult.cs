namespace Itmo.ObjectOrientedProgramming.Lab3;

public abstract record ApplySpellResult
{
    public sealed record Success : ApplySpellResult;

    public sealed record UnitIsntFound : ApplySpellResult;
}
