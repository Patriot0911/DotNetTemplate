using AutoMapper;
using AutoMapper.QueryableExtensions;
using DotNetBase.Application.Common.Caching;
using DotNetBase.Domain.Models.Examples;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace DotNetBase.Application.Features.Examples.Queries.GetAllExamples
{
    public class GetAllExamplesQueryHandler(
        IExampleRepository exampleRepository,
        IMapper mapper,
        ICacheService cache
    ) : IQueryHandler<GetAllExamplesQuery, ExampleResponse[]>
    {
        public async ValueTask<ExampleResponse[]> Handle(GetAllExamplesQuery query, CancellationToken cancellationToken)
        {
            return await cache.GetOrCreateAsync(
                CacheKeys.Examples.All,
                async ct => await exampleRepository.GetAll()
                    .OrderBy(e => e.Id)
                    .ProjectTo<ExampleResponse>(mapper.ConfigurationProvider)
                    .ToArrayAsync(ct),
                cancellationToken);
        }
    }
}
