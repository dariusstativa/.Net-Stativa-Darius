using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace Lab04.Middleware
{
    public class CorrelationIdMiddleware
    {
        private const string CorrelationIdHeader = "X-Correlation-ID";
        private readonly RequestDelegate _next;
        private readonly ILogger<CorrelationIdMiddleware> _logger;

        public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
           
            string correlationId =
                context.Request.Headers.ContainsKey(CorrelationIdHeader)
                    ? context.Request.Headers[CorrelationIdHeader].ToString()
                    : Guid.NewGuid().ToString("N");

           
            context.Response.Headers[CorrelationIdHeader] = correlationId;

          
            using (_logger.BeginScope(new Dictionary<string, object>
                   {
                       ["CorrelationId"] = correlationId
                   }))
            {
                _logger.LogInformation("Correlation ID set: {CorrelationId}", correlationId);

                await _next(context);  
            }
        }
    }
}