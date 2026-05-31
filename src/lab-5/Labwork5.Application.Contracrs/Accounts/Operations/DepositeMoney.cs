namespace Labwork5.Application.Contracrs.Accounts.Operations;

public static class DepositeMoney
{
    public readonly record struct Request(long AccountNumber, decimal Amount);

    public abstract record Response
    {
        public sealed record Success : Response;

        public sealed record Failure(string Message) : Response;
    }
}
