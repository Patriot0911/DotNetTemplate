using DotNetBase.Domain.Models.Examples;
using Mediator;

namespace DotNetBase.Application.Features.Examples.Queries.GetAllExamples
{
    public record GetAllExamplesQuery : IQuery<ExampleResponse[]>;
}
