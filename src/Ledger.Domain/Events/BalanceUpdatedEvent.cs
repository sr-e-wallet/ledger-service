using Ledger.Domain.Common;

namespace Ledger.Domain.Events;

public record BalanceUpdatedEvent(
    Guid AccountId,
    Guid TransactionId,
    decimal PreviousBalance,
    decimal NewBalance,
    string Currency,
    string OperationType
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
