using FluentValidation;

namespace DotNetBase.Application.Features.Auth.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(c => c.Model).NotNull();
            RuleFor(c => c.Model.Email).NotEmpty().MaximumLength(256);
            RuleFor(c => c.Model.Password).NotEmpty().MaximumLength(128);
        }
    }
}
