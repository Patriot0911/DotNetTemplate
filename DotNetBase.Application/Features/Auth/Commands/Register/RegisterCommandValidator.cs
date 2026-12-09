using FluentValidation;

namespace DotNetBase.Application.Features.Auth.Commands.Register
{
    public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(c => c.Model).NotNull();
            RuleFor(c => c.Model.Email).NotEmpty().EmailAddress().MaximumLength(256);
            RuleFor(c => c.Model.DisplayName).NotEmpty().MaximumLength(100);
            RuleFor(c => c.Model.Password)
                .NotEmpty()
                .MinimumLength(8)
                .MaximumLength(128)
                .Matches("[A-Za-z]").WithMessage("Password must contain at least one letter.")
                .Matches("[0-9]").WithMessage("Password must contain at least one digit.");
        }
    }
}
