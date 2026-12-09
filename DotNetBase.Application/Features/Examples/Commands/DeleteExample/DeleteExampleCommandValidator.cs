using FluentValidation;

namespace DotNetBase.Application.Features.Examples.Commands.DeleteExample
{
    public class DeleteExampleCommandValidator : AbstractValidator<DeleteExampleCommand>
    {
        public DeleteExampleCommandValidator()
        {
            RuleFor(c => c.Id).GreaterThan(0);
        }
    }
}
