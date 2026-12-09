using Mediator;

namespace DotNetBase.Application.Features.Examples.Commands.DeleteExample
{
    public record DeleteExampleCommand(int Id) : ICommand;
}
