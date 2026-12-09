using DotNetBase.Domain.Models.Examples;
using Mediator;

namespace DotNetBase.Application.Features.Examples.Queries.GetExampleById
{
    public record GetExampleByIdQuery(int Id) : IQuery<ExampleResponse>;
}
