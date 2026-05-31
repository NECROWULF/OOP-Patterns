using SourceKit.Generators.Builder.Annotations;

namespace Labwork5.Application.Abstractions.Persistance.Queries;

[GenerateBuilder]
public partial record SessionQuery(Guid[] SessionIds);
