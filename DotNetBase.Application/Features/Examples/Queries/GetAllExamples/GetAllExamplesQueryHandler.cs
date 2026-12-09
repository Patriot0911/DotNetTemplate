using AutoMapper;
using AutoMapper.QueryableExtensions;
using DotNetBase.Domain.Models.Examples;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace DotNetBase.Application.Features.Examples.Queries.GetAllExamples
{
    public class GetAllExamplesQueryHandler(
        IExampleRepository exampleRepository,
        IMapper mapper
    ) : IQueryHandler<GetAllExamplesQuery, ExampleResponse[]>
    {
        public async ValueTask<ExampleResponse[]> Handle(GetAllExamplesQuery query, CancellationToken cancellationToken)
        {
            return await exampleRepository.GetAll()
                .OrderBy(e => e.Id)
                .ProjectTo<ExampleResponse>(mapper.ConfigurationProvider)
                .ToArrayAsync(cancellationToken);
        }
    }
}
