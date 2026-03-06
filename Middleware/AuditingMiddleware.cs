using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Middleware to log all incoming requests and outgoing responses for auditing purposes.
    /// </summary>
    public class AuditingMiddleware
    {
        private readonly RequestDelegate _next;

        public AuditingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Log incoming request
            var request = context.Request;
            Console.WriteLine($"Incoming Request: {request.Method} {request.Path} at {DateTime.UtcNow}");

            await _next(context);

            // Log outgoing response
            Console.WriteLine($"Outgoing Response: {context.Response.StatusCode} for {request.Method} {request.Path} at {DateTime.UtcNow}");
        }
    }
}
