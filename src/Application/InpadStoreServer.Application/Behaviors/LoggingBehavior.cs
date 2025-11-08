using MediatR;
using Microsoft.Extensions.Logging;
using Result = InpadStoreServer.Domain.Common.Result.Result;


namespace InpadStoreServer.Application.Behaviors;

public class LoggingPipelineBehavior<TRequest, TResponse> 
    : IPipelineBehavior<TRequest, TResponse> 
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    private readonly ILogger<LoggingPipelineBehavior<TRequest, TResponse>> _logger;

    public LoggingPipelineBehavior(ILogger<LoggingPipelineBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }
    
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, 
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting request {@RequestName}, {@DateTime}", typeof(TRequest).Name, DateTime.Now);

        var result = await next();

        if (result.IsFailure)
        {
            _logger.LogError(
                "Result failure {@RequestName}, {@Errors} {@DateTime}",
                typeof(TRequest).Name,
                result.Errors,
                DateTime.Now);
        }
    
        _logger.LogInformation("Completed request {Name} object {@Response}", typeof(TResponse).Name, typeof(TResponse));
                
        return result;
    }
}