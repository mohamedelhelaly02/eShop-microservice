using MediatR;
using Microsoft.Extensions.Logging;

namespace Ordering.Application.Behaviors;

public sealed class UnhandledExceptionBehavior<TRequest, TResponse>(
    ILogger<TRequest> logger) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken);
        }
        catch (Exception ex)
        {
            var requestName = typeof(TRequest).Name;

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation($"Unhandled Exception Occured with request name : {requestName}", ex);

            throw;
        }
    }
}
