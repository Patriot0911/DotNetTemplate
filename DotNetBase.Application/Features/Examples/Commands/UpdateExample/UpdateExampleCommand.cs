using DotNetBase.Domain.Models.Examples;
using Mediator;

namespace DotNetBase.Application.Features.Examples.Commands.UpdateExample
{
    public record UpdateExampleCommand(int Id, UpdateExampleRequest Model) : ICommand<ExampleResponse>;
}
