using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SovereignWealth.Domain.Exceptions;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace SovereignWealth.API.Middlewares
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "[SOVEREIGN SYSTEM FALHA]: {Message}", exception.Message);

            var problemDetails = new ProblemDetails
            {
                Instance = httpContext.Request.Path
            };

            if (exception is DomainException domainException)
            {
                problemDetails.Status = StatusCodes.Status400BadRequest;
                problemDetails.Title = "Violação de Regra de Negócio";
                problemDetails.Detail = domainException.Message;
            }
            else if (exception is UnauthorizedAccessException)
            {
                problemDetails.Status = StatusCodes.Status403Forbidden;
                problemDetails.Title = "Acesso Negado";
                problemDetails.Detail = "Você não tem permissão para executar esta ação.";
            }
            else
            {
                problemDetails.Status = StatusCodes.Status500InternalServerError;
                problemDetails.Title = "Erro Interno do Servidor";
                problemDetails.Detail = "Ocorreu uma falha estrutural inesperada. O sistema já registrou o incidente para análise.";
            }

            httpContext.Response.StatusCode = problemDetails.Status.Value;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}