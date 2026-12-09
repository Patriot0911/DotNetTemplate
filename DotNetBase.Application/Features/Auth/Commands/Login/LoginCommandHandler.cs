using DotNetBase.Application.Common.Auth;
using DotNetBase.Domain.Models.Auth;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Commands.Login
{
    public class LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IAuthTokenIssuer authTokenIssuer
    ) : ICommandHandler<LoginCommand, AuthResponse>
    {
        private const string InvalidCredentials = "Invalid email or password.";

        public async ValueTask<AuthResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
        {
            var email = EmailNormalizer.Normalize(command.Model.Email);
            var user = await userRepository.GetFirst(u => u.Email == email); // tracked

            if (user is null)
            {
                // Spend comparable time to a real check so response timing does not reveal registered emails.
                passwordHasher.Hash(command.Model.Password);
                throw new UnauthorizedAccessException(InvalidCredentials);
            }

            var check = passwordHasher.Verify(user.PasswordHash, command.Model.Password);
            if (check == PasswordCheck.Failed || !user.IsActive)
                throw new UnauthorizedAccessException(InvalidCredentials);

            if (check == PasswordCheck.SuccessRehashNeeded)
                user.PasswordHash = passwordHasher.Hash(command.Model.Password);

            user.LastLoginAt = DateTime.UtcNow;

            var response = await authTokenIssuer.IssueAsync(user, Guid.NewGuid());
            await userRepository.SaveChangesAsync();

            return response;
        }
    }
}
