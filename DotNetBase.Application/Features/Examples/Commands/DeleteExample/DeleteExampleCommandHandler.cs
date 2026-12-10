using DotNetBase.Application.Common.Caching;
using DotNetBase.Application.Common.Exceptions;
using DotNetBase.Domain.Entities;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Examples.Commands.DeleteExample
{
    public class DeleteExampleCommandHandler(
        IExampleRepository exampleRepository,
        ICacheService cache
    ) : ICommandHandler<DeleteExampleCommand>
    {
        public async ValueTask<Unit> Handle(DeleteExampleCommand command, CancellationToken cancellationToken)
        {
            var example = await exampleRepository.GetFirst(e => e.Id == command.Id)
                ?? throw new NotFoundException(nameof(Example), command.Id);

            exampleRepository.Delete(example);
            await exampleRepository.SaveChangesAsync();
            await cache.RemoveGroupAsync(CacheKeys.Examples.Group, cancellationToken);

            return Unit.Value;
        }
    }
}
