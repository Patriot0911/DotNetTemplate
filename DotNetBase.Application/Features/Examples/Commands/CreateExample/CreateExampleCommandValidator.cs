using FluentValidation;

namespace DotNetBase.Application.Features.Examples.Commands.CreateExample
{
    public class CreateExampleCommandValidator : AbstractValidator<CreateExampleCommand>
    {
        public CreateExampleCommandValidator()
        {
            RuleFor(c => c.Model).NotNull();
            RuleFor(c => c.Model.Name).NotEmpty().MaximumLength(200);
            RuleFor(c => c.Model.Description).MaximumLength(2000);
        }
    }
}
