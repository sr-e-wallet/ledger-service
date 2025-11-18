using Ledger.Domain.Common;
using Ledger.Domain.Enums;

namespace Ledger.Domain.Events;

public record TransactionFailedEvent(
    Guid TransactionId,
    TransactionType Type,
    decimal Amount,
    string Currency,
    string Reason
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
