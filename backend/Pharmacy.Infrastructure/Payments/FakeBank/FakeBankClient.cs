using System.Collections.Concurrent;

namespace Pharmacy.Infrastructure.Payments.FakeBank;

public enum FakeBankStatus
{
    Approved = 0,
    Declined = 51,
    InvalidCard = 14,
    NotFound = 25
}

public class FakeBankPaymentRequest
{
    public required string MerchantReference { get; init; }
    public required long AmountMinor { get; init; }
    public int CurrencyCode { get; init; } = 980;
    public required string Pan { get; init; }
    public required string HolderName { get; init; }
}

public class FakeBankResponse
{
    public FakeBankStatus Status { get; init; }
    public string? Rrn { get; init; }
    public string Message { get; init; } = string.Empty;
}

public class FakeBankClient
{
    public const string DeclinedTestCard = "4000000000000002";
    private const string RrnPrefix = "FB";

    private readonly ConcurrentDictionary<string, long> _captured = new();

    public Task<FakeBankResponse> AuthorizeAndCaptureAsync(FakeBankPaymentRequest request, CancellationToken ct = default)
    {
        var pan = new string(request.Pan.Where(char.IsDigit).ToArray());

        if (pan.Length is < 13 or > 19 || !PassesLuhn(pan))
            return Task.FromResult(new FakeBankResponse { Status = FakeBankStatus.InvalidCard, Message = "INVALID PAN" });

        if (pan == DeclinedTestCard)
            return Task.FromResult(new FakeBankResponse { Status = FakeBankStatus.Declined, Message = "INSUFFICIENT FUNDS" });

        var rrn = $"{RrnPrefix}{DateTime.UtcNow:yyMMddHHmmss}{Random.Shared.Next(1000, 10000)}";
        _captured[rrn] = request.AmountMinor;
        return Task.FromResult(new FakeBankResponse { Status = FakeBankStatus.Approved, Rrn = rrn, Message = "APPROVED" });
    }

    public Task<FakeBankResponse> ReverseAsync(string rrn, long amountMinor, CancellationToken ct = default)
    {
        var known = _captured.TryGetValue(rrn, out var captured);
        if (!rrn.StartsWith(RrnPrefix, StringComparison.Ordinal) || amountMinor <= 0 || (known && amountMinor > captured))
            return Task.FromResult(new FakeBankResponse { Status = FakeBankStatus.NotFound, Message = "TXN NOT FOUND" });

        if (known) _captured[rrn] = captured - amountMinor;
        return Task.FromResult(new FakeBankResponse { Status = FakeBankStatus.Approved, Rrn = rrn, Message = "REVERSED" });
    }

    private static bool PassesLuhn(string digits)
    {
        var sum = 0;
        var doubleIt = false;
        for (var i = digits.Length - 1; i >= 0; i--)
        {
            var d = digits[i] - '0';
            if (doubleIt && (d *= 2) > 9) d -= 9;
            sum += d;
            doubleIt = !doubleIt;
        }
        return sum % 10 == 0;
    }
}
