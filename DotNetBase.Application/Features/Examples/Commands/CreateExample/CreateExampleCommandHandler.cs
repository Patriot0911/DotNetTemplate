using AutoMapper;
using DotNetBase.Application.Common.Caching;
using DotNetBase.Domain.Entities;
using DotNetBase.Domain.Models.Examples;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Examples.Commands.CreateExample
{
    public class CreateExampleCommandHandler(
        IExampleRepository exampleRepository,
        IMapper mapper,
        ICacheService cache
    ) : ICommandHandler<CreateExampleCommand, ExampleResponse>
    {
        public async ValueTask<ExampleResponse> Handle(CreateExampleCommand command, CancellationToken cancellationToken)
        {
            var example = mapper.Map<Example>(command.Model);

            await exampleRepository.AddAsync(example);
            await exampleRepository.SaveChangesAsync();
            await cache.RemoveGroupAsync(CacheKeys.Examples.Group, cancellationToken);

            return mapper.Map<ExampleResponse>(example);
        }
    }
}
