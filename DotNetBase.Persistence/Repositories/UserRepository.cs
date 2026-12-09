using DotNetBase.Domain.Entities.Auth;
using DotNetBase.Persistence.Contexts;
using DotNetBase.Persistence.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace DotNetBase.Persistence.Repositories
{
    public class UserRepository(ApplicationDbContext dbContext)
        : RepositoryBase<User>(dbContext), IUserRepository
    {
        public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken)
            => DataContext.Set<User>().AnyAsync(u => u.Email == normalizedEmail, cancellationToken);
    }
}
