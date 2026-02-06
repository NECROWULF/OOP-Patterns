using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Operations;

public static class CreateSession
{
    public readonly record struct Request(long AccountNumber, int Pin);

    public abstract record Response
    {
        public record Success(SessionDto Session) : Response;

        public record Failure(string Message) : Response;
    }
}
