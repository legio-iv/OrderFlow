using Microsoft.AspNetCore.Mvc;

namespace OrderFlow.WebAPI.Infrastructure; 
internal static class ExceptionsHandler {
    internal static IResult HandleException<T>(Exception exception, ILogger<T> logger = default, CancellationToken cancellationToken = default) {
        ProblemDetails problemDetails = new();
        switch (exception) {
            case OperationCanceledException when cancellationToken.IsCancellationRequested:
                // El usuario desconectó o canceló la petición (ASP.NET Core canceló este token)
                problemDetails.Title = "Petición cancelada por el usuario";
                problemDetails.Detail = exception.Message;
                problemDetails.Status = StatusCodes.Status499ClientClosedRequest;
                break;
            case TaskCanceledException ex when (ex.InnerException is TimeoutException):
                problemDetails.Title = "La solicitud excedió el tiempo asignado de procesamiento";
                problemDetails.Detail = exception.Message;
                problemDetails.Status = StatusCodes.Status504GatewayTimeout;
                break;
            case HttpRequestException httpRequestException:
                problemDetails.Title = httpRequestException.StatusCode.ToString();
                problemDetails.Detail = httpRequestException.Message;
                problemDetails.Status = (int?)httpRequestException.StatusCode;
                break;
            default:
                problemDetails.Title = "Error en la solicitud";
                problemDetails.Detail = exception.Message;
                problemDetails.Status = StatusCodes.Status500InternalServerError;
                break;
        }
        logger.LogError(exception.Message);
        return Results.Problem(problemDetails);
    }
}