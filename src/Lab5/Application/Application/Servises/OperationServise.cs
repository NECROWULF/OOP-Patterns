using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Application.Mapping;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Operations.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Domain.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Application.Servises;

public class OperationServise : IOperationServise
{
    private readonly IPersistenceContext _context;

    public OperationServise(IPersistenceContext context)
    {
        _context = context;
    }

    public ShowOperationHistory.Response ShowOperationHistory(ShowOperationHistory.Request request)
    {
        IEnumerable<Operation> operations = _context.Operations
            .Query(OperationQuery.Build(builder => builder.WithNumber(new AccountNumber(request.AccountNumber))));
        return new ShowOperationHistory.Response(operations.MapToDto());
    }
}
