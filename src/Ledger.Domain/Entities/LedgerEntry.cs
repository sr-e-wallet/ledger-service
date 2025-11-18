using Ledger.Domain.Common;
using Ledger.Domain.Enums;

namespace Ledger.Domain.Entities;

public class LedgerEntry : Entity
{
    public Guid TransactionId { get; private set; }
    public Guid AccountId { get; private set; }
    public EntryType EntryType { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; }
    public decimal BalanceAfter { get; private set; }
    public string? Description { get; private set; }

    private LedgerEntry() 
    { 
        Currency = string.Empty;
    }

    public LedgerEntry(
        Guid transactionId,
        Guid accountId,
        EntryType entryType,
        decimal amount,
        string currency,
        decimal balanceAfter,
        string? description = null)
    {
        if (transactionId == Guid.Empty)
            throw new ArgumentException("TransactionId cannot be empty", nameof(transactionId));

        if (accountId == Guid.Empty)
            throw new ArgumentException("AccountId cannot be empty", nameof(accountId));

        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty", nameof(currency));

        TransactionId = transactionId;
        AccountId = accountId;
        EntryType = entryType;
        Amount = amount;
        Currency = currency.ToUpperInvariant();
        BalanceAfter = balanceAfter;
        Description = description;
    }

    public override string ToString()
    {
        return $"{EntryType} {Amount:N2} {Currency} - Account: {AccountId} - Balance After: {BalanceAfter:N2}";
    }
}
