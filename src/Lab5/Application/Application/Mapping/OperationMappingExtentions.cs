using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Operations.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Application.Mapping;

public static class OperationMappingExtentions
{
    public static OperationTypeDto MapToDto(this OperationType operationType) => operationType switch
    {
        OperationType.CheckBalance => OperationTypeDto.CheckBalance,
        OperationType.DepositeMoney => OperationTypeDto.DepositeMoney,
        OperationType.WithdrawMoney => OperationTypeDto.WithdrawMoney,
        _ => throw new ArgumentOutOfRangeException(nameof(operationType), operationType, null),
    };

    public static OperationDto MapToDto(this Operation operation)
    {
        return new OperationDto(operation.Id.Id, operation.AccountNumber.Number, operation.OperationType.MapToDto());
    }

    public static OperationHistoryDto MapToDto(this IEnumerable<Operation> operations)
    {
        IEnumerable<OperationDto> operationDtos = [];
        foreach (Operation operation in operations)
        {
            operationDtos.Append(operation.MapToDto());
        }

        return new OperationHistoryDto(operationDtos);
    }
}
