using Ledger.Domain.Common;
using Ledger.Domain.Enums;

namespace Ledger.Domain.Events;

public record TransactionReversedEvent(
    Guid TransactionId,
    TransactionType Type,
    decimal Amount,
    string Currency
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
