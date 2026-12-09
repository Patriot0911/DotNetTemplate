using DotNetBase.Application.Common.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.SignalR;

namespace DotNetBase.WebAPI.Realtime.Filters
{
    // Hub counterpart of GlobalExceptionHandler. Known application exceptions become HubException, whose message
    // always reaches the client. Anything else is rethrown unchanged: the client gets a generic error
    // (details only with EnableDetailedErrors, i.e. Development).
    // No logging here: SignalR already logs every failed invocation (DefaultHubDispatcher, Error, with stack trace).
    public class HubExceptionFilter : IHubFilter
    {
        public async ValueTask<object?> InvokeMethodAsync(
            HubInvocationContext invocationContext,
            Func<HubInvocationContext, ValueTask<object?>> next)
        {
            try
            {
                return await next(invocationContext);
            }
            catch (Exception exception) when (MapException(exception) is { } message)
            {
                throw new HubException(message, exception);
            }
        }

        // Client-facing message, or null when the exception is unexpected.
        private static string? MapException(Exception exception) => exception switch
        {
            ValidationException ex => "Validation failed: " + string.Join("; ",
                ex.Errors.Select(failure => $"{failure.PropertyName}: {failure.ErrorMessage}")),
            NotFoundException ex => ex.Message,
            ConflictException ex => ex.Message,
            UnauthorizedAccessException ex => ex.Message,
            _ => null
        };
    }
}
