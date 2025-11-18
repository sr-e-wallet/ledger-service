namespace Ledger.Infrastructure.Messaging.Events;

public record LedgerTransactionCompletedEvent
{
    public Guid TransactionId { get; init; }
    public string Type { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public Guid? SourceAccountId { get; init; }
    public Guid? DestinationAccountId { get; init; }
    public DateTime CompletedAt { get; init; }
}

public record LedgerBalanceUpdatedEvent
{
    public Guid AccountId { get; init; }
    public Guid TransactionId { get; init; }
    public decimal PreviousBalance { get; init; }
    public decimal NewBalance { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string OperationType { get; init; } = string.Empty;
    public DateTime UpdatedAt { get; init; }
}

public record LedgerTransactionFailedEvent
{
    public Guid TransactionId { get; init; }
    public string Type { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public string Currency { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public DateTime FailedAt { get; init; }
}
