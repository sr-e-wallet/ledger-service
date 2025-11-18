using Ledger.Domain.Common;
using Ledger.Domain.Enums;
using Ledger.Domain.Events;
using Ledger.Domain.ValueObjects;

namespace Ledger.Domain.Entities;

public class Transaction : AggregateRoot
{
    public TransactionType Type { get; private set; }
    public TransactionStatus Status { get; private set; }
    public Money Amount { get; private set; }
    public Guid? SourceAccountId { get; private set; }
    public Guid? DestinationAccountId { get; private set; }
    public string? Description { get; private set; }
    public string? ReferenceId { get; private set; }
    public string? Metadata { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private readonly List<LedgerEntry> _ledgerEntries = new();
    public IReadOnlyCollection<LedgerEntry> LedgerEntries => _ledgerEntries.AsReadOnly();

    private Transaction() 
    { 
        Amount = null!;
    }

    public Transaction(
        TransactionType type,
        Money amount,
        Guid? sourceAccountId,
        Guid? destinationAccountId,
        string? description = null,
        string? referenceId = null,
        string? metadata = null)
    {
        if (amount.Amount <= 0)
            throw new ArgumentException("Transaction amount must be positive", nameof(amount));

        ValidateTransactionAccounts(type, sourceAccountId, destinationAccountId);

        Type = type;
        Status = TransactionStatus.PENDING;
        Amount = amount;
        SourceAccountId = sourceAccountId;
        DestinationAccountId = destinationAccountId;
        Description = description;
        ReferenceId = referenceId;
        Metadata = metadata;

        AddDomainEvent(new TransactionInitiatedEvent(
            Id,
            type,
            amount.Amount,
            amount.Currency,
            sourceAccountId,
            destinationAccountId
        ));
    }

    private void ValidateTransactionAccounts(TransactionType type, Guid? sourceAccountId, Guid? destinationAccountId)
    {
        switch (type)
        {
            case TransactionType.TRANSFER:
            case TransactionType.PAYMENT:
                if (sourceAccountId == null || destinationAccountId == null)
                    throw new ArgumentException($"{type} requires both source and destination accounts");
                break;

            case TransactionType.DEPOSIT:
                if (destinationAccountId == null)
                    throw new ArgumentException("Deposit requires a destination account");
                break;

            case TransactionType.WITHDRAWAL:
                if (sourceAccountId == null)
                    throw new ArgumentException("Withdrawal requires a source account");
                break;

            case TransactionType.ADJUSTMENT:
                if (sourceAccountId == null && destinationAccountId == null)
                    throw new ArgumentException("Adjustment requires at least one account");
                break;
        }
    }

    public void AddLedgerEntry(LedgerEntry entry)
    {
        if (Status != TransactionStatus.PENDING)
            throw new InvalidOperationException("Cannot add ledger entries to a non-pending transaction");

        _ledgerEntries.Add(entry);
    }

    public void Complete()
    {
        if (Status != TransactionStatus.PENDING)
            throw new InvalidOperationException($"Cannot complete transaction in {Status} status");

        if (!_ledgerEntries.Any())
            throw new InvalidOperationException("Cannot complete transaction without ledger entries");

        // Validate double-entry bookkeeping
        var totalDebits = _ledgerEntries.Where(e => e.EntryType == EntryType.DEBIT).Sum(e => e.Amount);
        var totalCredits = _ledgerEntries.Where(e => e.EntryType == EntryType.CREDIT).Sum(e => e.Amount);

        if (totalDebits != totalCredits)
            throw new InvalidOperationException($"Transaction entries are not balanced. Debits: {totalDebits}, Credits: {totalCredits}");

        Status = TransactionStatus.COMPLETED;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new TransactionCompletedEvent(
            Id,
            Type,
            Amount.Amount,
            Amount.Currency,
            SourceAccountId,
            DestinationAccountId
        ));
    }

    public void Fail(string reason)
    {
        if (Status != TransactionStatus.PENDING)
            throw new InvalidOperationException($"Cannot fail transaction in {Status} status");

        Status = TransactionStatus.FAILED;
        UpdatedAt = DateTime.UtcNow;
        Metadata = string.IsNullOrEmpty(Metadata) 
            ? $"{{\"failure_reason\": \"{reason}\"}}" 
            : Metadata + $", {{\"failure_reason\": \"{reason}\"}}";

        AddDomainEvent(new TransactionFailedEvent(
            Id,
            Type,
            Amount.Amount,
            Amount.Currency,
            reason
        ));
    }

    public void Reverse()
    {
        if (Status != TransactionStatus.COMPLETED)
            throw new InvalidOperationException("Only completed transactions can be reversed");

        Status = TransactionStatus.REVERSED;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new TransactionReversedEvent(Id, Type, Amount.Amount, Amount.Currency));
    }
}
