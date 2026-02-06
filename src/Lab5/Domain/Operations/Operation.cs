using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Domain.Operations;

public record Operation(OperationId Id, AccountNumber AccountNumber, OperationType OperationType);
