using Ledger.Domain.Common;

namespace Ledger.Domain.ValueObjects;

public class Balance : ValueObject
{
    public decimal CurrentBalance { get; private set; }
    public decimal AvailableBalance { get; private set; }
    public decimal HoldAmount { get; private set; }
    public string Currency { get; private set; }

    private Balance() { Currency = string.Empty; }

    public Balance(decimal currentBalance, decimal availableBalance, decimal holdAmount, string currency)
    {
        if (currentBalance < 0)
            throw new ArgumentException("Current balance cannot be negative", nameof(currentBalance));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty", nameof(currency));

        CurrentBalance = currentBalance;
        AvailableBalance = availableBalance;
        HoldAmount = holdAmount;
        Currency = currency.ToUpperInvariant();
    }

    public static Balance Zero(string currency) => new Balance(0, 0, 0, currency);

    public Balance Credit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Credit amount must be positive", nameof(amount));

        return new Balance(
            CurrentBalance + amount,
            AvailableBalance + amount,
            HoldAmount,
            Currency
        );
    }

    public Balance Debit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Debit amount must be positive", nameof(amount));

        if (AvailableBalance < amount)
            throw new InvalidOperationException($"Insufficient available balance. Available: {AvailableBalance}, Required: {amount}");

        return new Balance(
            CurrentBalance - amount,
            AvailableBalance - amount,
            HoldAmount,
            Currency
        );
    }

    public Balance Hold(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Hold amount must be positive", nameof(amount));

        if (AvailableBalance < amount)
            throw new InvalidOperationException($"Insufficient available balance to hold. Available: {AvailableBalance}, Required: {amount}");

        return new Balance(
            CurrentBalance,
            AvailableBalance - amount,
            HoldAmount + amount,
            Currency
        );
    }

    public Balance ReleaseHold(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Release amount must be positive", nameof(amount));

        if (HoldAmount < amount)
            throw new InvalidOperationException($"Cannot release more than held. Held: {HoldAmount}, Release: {amount}");

        return new Balance(
            CurrentBalance,
            AvailableBalance + amount,
            HoldAmount - amount,
            Currency
        );
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return CurrentBalance;
        yield return AvailableBalance;
        yield return HoldAmount;
        yield return Currency;
    }

    public override string ToString() => $"Current: {CurrentBalance:N2}, Available: {AvailableBalance:N2}, Hold: {HoldAmount:N2} {Currency}";
}
