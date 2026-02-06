using Itmo.ObjectOrientedProgramming.Lab5.Domain.Accounts;
using SourceKit.Generators.Builder.Annotations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Queries;

[GenerateBuilder]
public partial record AccountQuery(AccountNumber[] Numbers);
