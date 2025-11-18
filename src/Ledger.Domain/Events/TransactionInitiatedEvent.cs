using Ledger.Domain.Common;
using Ledger.Domain.Enums;

namespace Ledger.Domain.Events;

public record TransactionInitiatedEvent(
    Guid TransactionId,
    TransactionType Type,
    decimal Amount,
    string Currency,
    Guid? SourceAccountId,
    Guid? DestinationAccountId
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
