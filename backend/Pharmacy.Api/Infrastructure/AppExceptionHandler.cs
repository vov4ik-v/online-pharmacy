using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pharmacy.Application.Common.Exceptions;
using Pharmacy.Domain.Common;

namespace Pharmacy.Api.Infrastructure;

public class AppExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not (AppException or DomainException)) return false;

        var (status, title) = exception switch
        {
            ConflictException => (StatusCodes.Status409Conflict, "Конфлікт"),
            NotFoundException => (StatusCodes.Status404NotFound, "Не знайдено"),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Не авторизовано"),
            CheckoutValidationException or BusinessRuleException or DomainException => (StatusCodes.Status422UnprocessableEntity, "Порушено бізнес-правило"),
            _ => (StatusCodes.Status400BadRequest, "Помилка запиту")
        };

        var details = new ProblemDetails { Status = status, Title = title, Detail = exception.Message };
        if (exception is CheckoutValidationException checkout)
            details.Extensions["issues"] = checkout.Issues;

        httpContext.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = details
        });
    }
}
