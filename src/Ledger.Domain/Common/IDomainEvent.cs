using MediatR;

namespace Ledger.Domain.Common;

public interface IDomainEvent : INotification
{
    DateTime OccurredOn { get; }
}
