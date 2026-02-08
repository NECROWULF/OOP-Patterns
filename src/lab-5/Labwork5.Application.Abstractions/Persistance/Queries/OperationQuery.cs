using Lab5.Domain.Accounts;
using SourceKit.Generators.Builder.Annotations;

namespace Labwork5.Application.Abstractions.Persistance.Queries;

[GenerateBuilder]
public partial record OperationQuery(AccountNumber[] Numbers);
