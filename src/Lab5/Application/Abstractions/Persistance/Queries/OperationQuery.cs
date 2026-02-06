using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;
using SourceKit.Generators.Builder.Annotations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Queries;

[GenerateBuilder]
public partial record OperationQuery(AccountNumber[] Numbers);
