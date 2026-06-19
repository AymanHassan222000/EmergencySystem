using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace EmergencySystem.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var requestId = Guid.NewGuid().ToString("N");

        _logger.LogInformation("[START] {RequestName} ({RequstId})", requestName, requestId);

        var stopwatch = Stopwatch.StartNew();

        try
        {
            var response = await next();
            stopwatch.Start();

            _logger.LogInformation("[END] {requestName} ({requestId}) completed in {ElapsedMs}ms",
                requestName, requestId, stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "[FAILED] {RequestName} ({RequestId}) after {ElapsedMs}ms",
                requestName, requestId, stopwatch.ElapsedMilliseconds);

            throw;
        }
    }
}
