using DotNetBase.Domain.Models.Examples;
using Mediator;

namespace DotNetBase.Application.Features.Examples.Commands.CreateExample
{
    public record CreateExampleCommand(CreateExampleRequest Model) : ICommand<ExampleResponse>;
}
