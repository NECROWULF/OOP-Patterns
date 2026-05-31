using Labwork5.Application.Contracrs.Sessions.Models;

namespace Labwork5.Application.Contracrs.Sessions.Operations;

public static class CreateAdminSession
{
    public readonly record struct Request(string Password);

    public abstract record Response
    {
        public record Success(AdminSessionDto Session) : Response;

        public record Failure(string Message) : Response;
    }
}
