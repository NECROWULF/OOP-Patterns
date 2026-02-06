using SourceKit.Generators.Builder.Annotations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistance.Queries;

[GenerateBuilder]
public partial record SessionQuery(Guid[] SessionIds);
