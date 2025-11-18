using Ledger.Domain.Common;
using Ledger.Domain.Enums;

namespace Ledger.Domain.Events;

public record AccountCreatedEvent(
    Guid AccountId,
    Guid UserId,
    AccountType AccountType,
    string Currency
) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
