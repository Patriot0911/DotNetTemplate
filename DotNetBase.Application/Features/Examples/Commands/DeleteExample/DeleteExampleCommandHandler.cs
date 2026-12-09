using DotNetBase.Application.Common.Exceptions;
using DotNetBase.Domain.Entities;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Examples.Commands.DeleteExample
{
    public class DeleteExampleCommandHandler(
        IExampleRepository exampleRepository
    ) : ICommandHandler<DeleteExampleCommand>
    {
        public async ValueTask<Unit> Handle(DeleteExampleCommand command, CancellationToken cancellationToken)
        {
            var example = await exampleRepository.GetFirst(e => e.Id == command.Id)
                ?? throw new NotFoundException(nameof(Example), command.Id);

            exampleRepository.Delete(example);
            await exampleRepository.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
