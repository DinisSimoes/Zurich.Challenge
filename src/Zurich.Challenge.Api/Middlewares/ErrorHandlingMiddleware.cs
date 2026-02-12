using Microsoft.AspNetCore.Mvc;
using System.Net;
using Zurich.Challenge.Application.Exceptions;
using Zurich.Challenge.Domain.Exceptions;

namespace Zurich.Challenge.Api.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(
            RequestDelegate next,
            ILogger<ErrorHandlingMiddleware> logger)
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

            // 404 — recurso não encontrado
            catch (InsuredNotFoundException ex)
            {
                _logger.LogWarning(ex, "Insured not found");

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.NotFound,
                    ex.Message);
            }

            // 400 — regra de negócio violada
            catch (DomainException ex)
            {
                _logger.LogWarning(ex, "Business rule violation");

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.BadRequest,
                    ex.Message);
            }

            // 500 — erro inesperado
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");

                await HandleExceptionAsync(
                    context,
                    HttpStatusCode.InternalServerError,
                    "An unexpected error occurred.");
            }
        }

        private static Task HandleExceptionAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string message)
        {
            var problem = new ProblemDetails
            {
                Title = message,
                Status = (int)statusCode,
                Type = $"https://httpstatuses.com/{(int)statusCode}"
            };

            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = problem.Status.Value;

            return context.Response.WriteAsJsonAsync(problem);
        }
    }
}
