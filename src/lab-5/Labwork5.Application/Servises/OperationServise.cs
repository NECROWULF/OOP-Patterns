using Lab5.Domain.Accounts;
using Lab5.Domain.Operations;
using Labwork.Application.Mapping;
using Labwork5.Application.Abstractions.Persistance;
using Labwork5.Application.Contracrs.Operations;
using Labwork5.Application.Contracrs.Operations.Operations;
using OperationQuery = Labwork5.Application.Abstractions.Persistance.Queries.OperationQuery;

namespace Labwork.Application.Servises;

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
