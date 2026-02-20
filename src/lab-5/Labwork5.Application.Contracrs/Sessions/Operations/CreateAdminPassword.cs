namespace Labwork5.Application.Contracrs.Sessions.Operations;

public static class CreateAdminPassword
{
    public readonly record struct Request(string Password);

    public abstract record Response
    {
        public record Success : Response;

        public record Failure(string Message) : Response;
    }
}
