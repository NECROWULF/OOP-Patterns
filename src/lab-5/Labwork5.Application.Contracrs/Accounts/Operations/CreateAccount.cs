using Labwork5.Application.Contracrs.Accounts.Models;

namespace Labwork5.Application.Contracrs.Accounts.Operations;

public static class CreateAccount
{
    public readonly record struct Request(int Pin);

    public sealed record Response(AccountDto Account);
}
