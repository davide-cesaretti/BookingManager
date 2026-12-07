using Virus.SharedKernel;

namespace SmartCoworking.Booking.Domain.Reservations;

public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    private Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Result<Money> Create(decimal amount, string currency = "EUR")
    {
        if (amount < 0)
            return Result.Failure<Money>(ReservationErrors.NegativeAmount);

        if (string.IsNullOrWhiteSpace(currency))
            return Result.Failure<Money>(Error.NullValue);

        return Result.Success(new Money(amount, currency.ToUpperInvariant()));
    }

    public static Money Zero(string currency = "EUR") => new(0m, currency.ToUpperInvariant());

    public Money Multiply(decimal factor) => new(Math.Round(Amount * factor, 2), Currency);

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Amount;
        yield return Currency;
    }
}