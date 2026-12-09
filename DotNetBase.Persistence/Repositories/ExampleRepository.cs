using DotNetBase.Domain.Entities;
using DotNetBase.Persistence.Contexts;
using DotNetBase.Persistence.Interfaces.Repositories;

namespace DotNetBase.Persistence.Repositories
{
    public class ExampleRepository(ApplicationDbContext dbContext)
        : RepositoryBase<Example>(dbContext), IExampleRepository;
}
