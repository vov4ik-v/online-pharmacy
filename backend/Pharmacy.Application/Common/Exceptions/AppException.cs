namespace Pharmacy.Application.Common.Exceptions;

public abstract class AppException(string message) : Exception(message);

public class ConflictException(string message) : AppException(message);

public class NotFoundException(string message) : AppException(message);

public class UnauthorizedException(string message) : AppException(message);

public class BusinessRuleException(string message) : AppException(message);

public class CheckoutValidationException(IReadOnlyList<Orders.Validation.CheckoutIssue> issues)
    : AppException(issues.Count > 0 ? issues[0].Message : "Замовлення не пройшло перевірку.")
{
    public IReadOnlyList<Orders.Validation.CheckoutIssue> Issues { get; } = issues;
}
