using FluentValidation;

namespace DotNetBase.Application.Features.Examples.Commands.UpdateExample
{
    public class UpdateExampleCommandValidator : AbstractValidator<UpdateExampleCommand>
    {
        public UpdateExampleCommandValidator()
        {
            RuleFor(c => c.Id).GreaterThan(0);
            RuleFor(c => c.Model).NotNull();
            RuleFor(c => c.Model.Name).NotEmpty().MaximumLength(200);
            RuleFor(c => c.Model.Description).MaximumLength(2000);
        }
    }
}
