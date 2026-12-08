
using WorkTrack.API.Middlewares;
using System.Diagnostics;

namespace WorkTrack.API.Middlewares
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation("Request Started");

            var stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "URL: {Path}", context.Request.Path);

            _logger.LogInformation(
                "Method: {Method}", context.Request.Method);

            await _next(context);

            stopwatch.Stop();

            _logger.LogInformation(
                "Execution Time: {Time} ms",
                stopwatch.ElapsedMilliseconds);
            _logger.LogInformation("Request Completed");
        }
    }
}
