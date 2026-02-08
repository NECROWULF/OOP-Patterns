using Labwork5.Application.Contracrs.Operations.Models;

namespace Labwork5.Application.Contracrs.Operations.Operations;

public static class ShowOperationHistory
{
    public readonly record struct Request(long AccountNumber);

    public sealed record Response(OperationHistoryDto OperationHistoryDto);
}
