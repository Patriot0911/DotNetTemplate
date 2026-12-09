using FluentValidation;

namespace DotNetBase.Application.Features.Examples.Queries.GetExampleById
{
    public class GetExampleByIdQueryValidator : AbstractValidator<GetExampleByIdQuery>
    {
        public GetExampleByIdQueryValidator()
        {
            RuleFor(q => q.Id).GreaterThan(0);
        }
    }
}
