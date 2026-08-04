using FitTrack.Common.Exceptions;
using Microsoft.SemanticKernel;
using System.Net;
using System.Text.Json;

namespace FitTrack.Web.Middleware
{
    /// <summary>
    /// Global middleware that catches ALL unhandled exceptions in the pipeline.
    /// </summary>
    public class GlobalExceptionHandlerMiddleware
    {

        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Intercepts the HTTP request, catches any unhandled exceptions, and logs them.
        /// </summary>
        /// <param name="context">
        /// A HttpContext object that encapsulates all HTTP-specific information about an individual HTTP request.
        /// </param>
        /// <returns>
        /// Completes the task of processing the HTTP request, either by passing it to the next middleware or by handling an exception.
        /// </returns>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Pass the request to the next middleware in the pipeline
                await _next(context);
            }
            catch (Exception ex)
            {
                if (ex is NotFoundException notFoundEx)
                {
                    await WriteErrorResponseAsync(context, HttpStatusCode.NotFound, notFoundEx.Message);
                    return;
                }
                
                if (ex is ForbiddenException forbiddenEx)
                {
                    await WriteErrorResponseAsync(context, HttpStatusCode.Forbidden, forbiddenEx.Message);
                    return;
                }

                if (ex is HttpOperationException httpEx)
                {
                    if (httpEx.StatusCode == HttpStatusCode.TooManyRequests)
                    {
                        await WriteErrorResponseAsync(context, HttpStatusCode.TooManyRequests, "You have exceeded the maximum number of prompts per minute. Please wait a moment and try again.");
                    }
                    else
                    {
                        await WriteErrorResponseAsync(context, HttpStatusCode.BadGateway, "The AI service is currently unavailable or returned an error.");
                    }
                    return;
                }

                // Log the full exception details 
                _logger.LogError(
                    ex,
                    "Unhandled exception on {RequestMethod} {RequestPath}. TraceId: {TraceId}",
                    context.Request.Method,
                    context.Request.Path,
                    context.TraceIdentifier
                );

                await WriteErrorResponseAsync(context, HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.");
            }
        }

        /// <summary>
        /// Writes a standardized error response to the HTTP context, indicating an internal server error.
        /// </summary>
        /// <param name="context">
        /// A HttpContext object that encapsulates all HTTP-specific information about an individual HTTP request.
        /// </param>
        /// <returns>
        /// Completes the task of writing the error response to the HTTP context.
        /// </returns>
        private static async Task WriteErrorResponseAsync(HttpContext context, HttpStatusCode statusCode, string message)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            
            var response = new
            {
                statusCode = context.Response.StatusCode,
                message = message
            };

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }

    }
}
