namespace Labwork5.Application.Contracrs.Accounts.Operations;

public static class WithdrawMoney
{
    public readonly record struct Request(Guid SessionId, long AccountNumber, decimal Amount);

    public abstract record Response
    {
        public record Success : Response;

        public record Failure(string Message) : Response;
    }
}
