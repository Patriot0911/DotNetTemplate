using FluentValidation;

namespace DotNetBase.Application.Features.Auth.Commands.Logout
{
    public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
            RuleFor(c => c.Model).NotNull();
            RuleFor(c => c.Model.RefreshToken).NotEmpty().MaximumLength(200);
        }
    }
}
