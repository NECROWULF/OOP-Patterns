using Labwork5.Application.Contracrs.Accounts.Models;

namespace Labwork5.Application.Contracrs.Accounts.Operations;

public static class ShowBalance
{
    public readonly record struct Request(Guid SessionId, long AccountNumber, decimal Amount);

    public abstract record Response
    {
        public sealed record Success(AccountDto Account) : Response;

        public sealed record Failure(string Message) : Response;
    }
}
