
namespace DotNetBase.Persistence.Interfaces
{
    public interface ICurrentUserService
    {
        public int? UserId { get; }
        public string? DisplayName { get; }
    }
}
