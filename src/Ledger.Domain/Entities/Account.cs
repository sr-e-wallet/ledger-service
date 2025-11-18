using Ledger.Domain.Common;
using Ledger.Domain.Enums;
using Ledger.Domain.Events;
using Ledger.Domain.ValueObjects;

namespace Ledger.Domain.Entities;

public class Account : AggregateRoot
{
    public Guid UserId { get; private set; }
    public AccountType AccountType { get; private set; }
    public Balance Balance { get; private set; }
    public bool IsActive { get; private set; }
    public string Currency { get; private set; }

    private Account() 
    { 
        Balance = null!;
        Currency = string.Empty;
    }

    public Account(Guid userId, AccountType accountType, string currency)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty", nameof(userId));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty", nameof(currency));

        UserId = userId;
        AccountType = accountType;
        Currency = currency.ToUpperInvariant();
        Balance = ValueObjects.Balance.Zero(currency);
        IsActive = true;

        AddDomainEvent(new AccountCreatedEvent(Id, userId, accountType, currency));
    }

    public void Credit(decimal amount, Guid transactionId)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot credit an inactive account");

        if (amount <= 0)
            throw new ArgumentException("Credit amount must be positive", nameof(amount));

        var previousBalance = Balance.CurrentBalance;
        Balance = Balance.Credit(amount);

        AddDomainEvent(new BalanceUpdatedEvent(
            Id,
            transactionId,
            previousBalance,
            Balance.CurrentBalance,
            Currency,
            "CREDIT"
        ));
    }

    public void Debit(decimal amount, Guid transactionId)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot debit an inactive account");

        if (amount <= 0)
            throw new ArgumentException("Debit amount must be positive", nameof(amount));

        var previousBalance = Balance.CurrentBalance;
        Balance = Balance.Debit(amount);

        AddDomainEvent(new BalanceUpdatedEvent(
            Id,
            transactionId,
            previousBalance,
            Balance.CurrentBalance,
            Currency,
            "DEBIT"
        ));
    }

    public void Hold(decimal amount)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot hold funds on an inactive account");

        Balance = Balance.Hold(amount);
    }

    public void ReleaseHold(decimal amount)
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot release hold on an inactive account");

        Balance = Balance.ReleaseHold(amount);
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
