using DotNetBase.Domain.Entities.Auth;

namespace DotNetBase.Persistence.Interfaces.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken);
    }
}
