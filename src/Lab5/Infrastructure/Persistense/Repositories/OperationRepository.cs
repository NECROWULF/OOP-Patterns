using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistense.Repositories;

public class OperationRepository : IOperationRepository
{
    private readonly List<Operation> _operations = [];

    public Operation Add(Operation operation)
    {
        operation = new Operation(
            new OperationId(_operations.Count + 1),
            operation.AccountNumber,
            operation.OperationType);
        _operations.Add(operation);
        return operation;
    }

    public IEnumerable<Operation> Query(OperationQuery query)
    {
        return _operations
            .Where(operation => query.Numbers is [] || query.Numbers.Contains(operation.AccountNumber));
    }
}
