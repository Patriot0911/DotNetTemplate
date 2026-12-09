namespace DotNetBase.Persistence.Interfaces
{
    public interface ICurrentUserService
    {
        int? UserId { get; }
        string? Email { get; }
        string? DisplayName { get; }
        Guid? SessionId { get; }
    }
}
