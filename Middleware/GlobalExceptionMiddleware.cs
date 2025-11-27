using System.Net;
using System.Text.Json;
using NutriFlow.Dtos;
using NutriFlow.Exceptions;

namespace NutriFlow.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            int statusCode = (int)HttpStatusCode.InternalServerError;
            string message = "An unexpected error occurred.";

            if (exception is ResourceNotFoundException rnfe)
            {
                statusCode = (int)HttpStatusCode.NotFound;
                message = rnfe.Message ?? "Resource not found.";
            }
            else
            {
                message = exception.Message;
            }

            context.Response.StatusCode = statusCode;
            var resultType = typeof(ApiResponse<object>);
            var response = ApiResponse<object>.Fail(message);
            var json = JsonSerializer.Serialize(response);
            return context.Response.WriteAsync(json);
        }
    }
}
