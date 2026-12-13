using Microsoft.AspNetCore.Mvc;
using Usuario.Domain.Exception;

namespace Usuario.Api.Middlewares;

public class GlobalErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalErrorHandlingMiddleware> _logger;
    private readonly IHostEnvironment _hostEnvironment;

    public GlobalErrorHandlingMiddleware(RequestDelegate next, ILogger<GlobalErrorHandlingMiddleware> logger, IHostEnvironment hostEnvironment)
    {
        _next = next;
        _logger = logger;
        _hostEnvironment = hostEnvironment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (status, titulo, detalhe) = exception switch
        {
            ExcecaoDeDominio => (StatusCodes.Status400BadRequest, "Erro de validação", exception.Message),
            NotFoundException => (StatusCodes.Status404NotFound, "Recurso não encontrado", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "Erro inesperado",
                  _hostEnvironment.IsDevelopment() ? exception.Message : "Ocorreu um erro inesperado.")
        };

        if (status == StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Erro não tratado em {Path}", context.Request.Path);

        var problem = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = detalhe,
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = context.TraceIdentifier;

        context.Response.StatusCode = status;
        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
    }
}
