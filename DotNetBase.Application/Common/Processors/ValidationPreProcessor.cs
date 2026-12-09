using FluentValidation;
using Mediator;

namespace DotNetBase.Application.Common.Processors
{
    internal class ValidationPreProcessor<TRequest, TResponse>(IValidator<TRequest>? validator = null)
        : MessagePreProcessor<TRequest, TResponse>
        where TRequest : IMessage
    {
        protected override async ValueTask Handle(TRequest message, CancellationToken cancellationToken)
        {
            if (validator != null)
            {
                await validator.ValidateAndThrowAsync(message, cancellationToken);
            }
        }
    }
}
