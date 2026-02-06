using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Operations.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Operations.Operations;

public static class ShowOperationHistory
{
    public readonly record struct Request(long AccountNumber);

    public sealed record Response(OperationHistoryDto OperationHistoryDto);
}
