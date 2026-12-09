using AutoMapper;
using DotNetBase.Application.Common.Exceptions;
using DotNetBase.Domain.Entities;
using DotNetBase.Domain.Models.Examples;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Examples.Commands.UpdateExample
{
    public class UpdateExampleCommandHandler(
        IExampleRepository exampleRepository,
        IMapper mapper
    ) : ICommandHandler<UpdateExampleCommand, ExampleResponse>
    {
        public async ValueTask<ExampleResponse> Handle(UpdateExampleCommand command, CancellationToken cancellationToken)
        {
            // GetFirst returns a tracked entity, so changes are picked up by SaveChanges.
            var example = await exampleRepository.GetFirst(e => e.Id == command.Id)
                ?? throw new NotFoundException(nameof(Example), command.Id);

            mapper.Map(command.Model, example);
            example.UpdatedAt = DateTime.UtcNow;

            await exampleRepository.SaveChangesAsync();

            return mapper.Map<ExampleResponse>(example);
        }
    }
}
