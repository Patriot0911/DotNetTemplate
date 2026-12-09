using DotNetBase.Application.Common.Auth;
using DotNetBase.Application.Common.Exceptions;
using DotNetBase.Domain.Entities.Auth;
using DotNetBase.Domain.Enums;
using DotNetBase.Domain.Models.Auth;
using DotNetBase.Persistence.Interfaces;
using DotNetBase.Persistence.Interfaces.Repositories;
using Mediator;

namespace DotNetBase.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IAuthTokenIssuer authTokenIssuer
    ) : ICommandHandler<RegisterCommand, AuthResponse>
    {
        public async ValueTask<AuthResponse> Handle(RegisterCommand command, CancellationToken cancellationToken)
        {
            var email = EmailNormalizer.Normalize(command.Model.Email);

            if (await userRepository.EmailExistsAsync(email, cancellationToken))
                throw new ConflictException("A user with this email already exists.");

            var user = new User
            {
                Email = email,
                DisplayName = command.Model.DisplayName.Trim(),
                PasswordHash = passwordHasher.Hash(command.Model.Password),
                Role = AuthRole.User,
                LastLoginAt = DateTime.UtcNow
            };

            await userRepository.AddAsync(user);
            await userRepository.SaveChangesAsync(); // user.Id is needed for the access token

            var response = await authTokenIssuer.IssueAsync(user, Guid.NewGuid());
            await userRepository.SaveChangesAsync();

            return response;
        }
    }
}
