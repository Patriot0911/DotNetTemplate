using FluentValidation;

namespace DotNetBase.Application.Features.Auth.Commands.RefreshToken
{
    public class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(c => c.Model).NotNull();
            RuleFor(c => c.Model.RefreshToken).NotEmpty().MaximumLength(200);
        }
    }
}
