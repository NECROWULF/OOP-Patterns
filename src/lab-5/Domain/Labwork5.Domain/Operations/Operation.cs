using Lab5.Domain.Accounts;

namespace Lab5.Domain.Operations;

public record Operation(OperationId Id, AccountNumber AccountNumber, OperationType OperationType);
