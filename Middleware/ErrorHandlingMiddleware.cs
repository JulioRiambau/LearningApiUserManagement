using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using System.Text.Json;

namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Middleware for standardized error handling across all endpoints.
    /// </summary>
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log the exception details
                Console.WriteLine($"Exception: {ex.Message}\nStackTrace: {ex.StackTrace}");
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = 500;
                var errorResponse = new
                {
                    Status = "Error",
                    Message = "An error occurred while processing your request.",
                    Timestamp = DateTime.UtcNow
                };
                var json = JsonSerializer.Serialize(errorResponse);
                await context.Response.WriteAsync(json);
            }
        }
    }
}
