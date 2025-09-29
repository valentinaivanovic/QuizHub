using KvizWebServer.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace KvizWebServer.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            switch (ex)
            {
                case NotFoundException:
                    context.Response.StatusCode = StatusCodes.Status404NotFound;
                    break;
                case AlreadyExistsException:
                    context.Response.StatusCode = StatusCodes.Status409Conflict;
                    break;
                case DataNotSavedException:
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
                case DataNotDeletedException:
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
                case UnauthorizedException:
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    break;
                case EntityIsReferencedException:
                    context.Response.StatusCode = StatusCodes.Status409Conflict;
                    break;
                case MissingValuesException:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    break;
                case BadRequestException:
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    break;
                default:
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    break;
            }

            var result = JsonSerializer.Serialize(new { message = ex.Message });

            return context.Response.WriteAsync(result);
        }
    }
}