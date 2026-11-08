using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Exceptions;

namespace Pharmacy.Api.Infrastructure;

public class AppExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not AppException appException) return false;

        var (status, title) = appException switch
        {
            ConflictException => (StatusCodes.Status409Conflict, "Конфлікт"),
            NotFoundException => (StatusCodes.Status404NotFound, "Не знайдено"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Не авторизовано"),
            _ => (StatusCodes.Status400BadRequest, "Помилка запиту")
        };

        httpContext.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails { Status = status, Title = title, Detail = appException.Message }
        });
    }
}
