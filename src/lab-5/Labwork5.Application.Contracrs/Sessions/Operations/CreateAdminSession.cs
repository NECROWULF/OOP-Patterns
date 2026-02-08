using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Operations;

public static class CreateAdminSession
{
    public readonly record struct Request(string Password);

    public abstract record Response
    {
        public record Success(AdminSessionDto Session) : Response;

        public record Failure(string Message) : Response;
    }
}
