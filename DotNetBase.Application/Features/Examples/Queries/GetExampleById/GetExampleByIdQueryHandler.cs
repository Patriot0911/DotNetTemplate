using AutoMapper;
using DotNetBase.Application.Common.Exceptions;
using DotNetBase.Domain.Entities;
using DotNetBase.Domain.Models.Examples;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Examples.Queries.GetExampleById
{
    public class GetExampleByIdQueryHandler(
        IExampleRepository exampleRepository,
        IMapper mapper
    ) : IQueryHandler<GetExampleByIdQuery, ExampleResponse>
    {
        public async ValueTask<ExampleResponse> Handle(GetExampleByIdQuery query, CancellationToken cancellationToken)
        {
            var example = await exampleRepository.GetAsync(e => e.Id == query.Id)
                ?? throw new NotFoundException(nameof(Example), query.Id);

            return mapper.Map<ExampleResponse>(example);
        }
    }
}
