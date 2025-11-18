using MediatR;
using Ledger.Domain.Events;
using Ledger.Infrastructure.Messaging;
using Ledger.Infrastructure.Messaging.Events;
using Microsoft.Extensions.Logging;

namespace Ledger.Infrastructure.EventHandlers;

public class BalanceUpdatedEventHandler : INotificationHandler<BalanceUpdatedEvent>
{
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<BalanceUpdatedEventHandler> _logger;

    public BalanceUpdatedEventHandler(
        IEventPublisher eventPublisher,
        ILogger<BalanceUpdatedEventHandler> logger)
    {
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Handle(BalanceUpdatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var kafkaEvent = new LedgerBalanceUpdatedEvent
            {
                AccountId = notification.AccountId,
                TransactionId = notification.TransactionId,
                PreviousBalance = notification.PreviousBalance,
                NewBalance = notification.NewBalance,
                Currency = notification.Currency,
                OperationType = notification.OperationType,
                UpdatedAt = notification.OccurredOn
            };

            await _eventPublisher.PublishAsync("ledger.balance.updated", kafkaEvent, cancellationToken);

            _logger.LogInformation(
                "Published balance updated event for account {AccountId}",
                notification.AccountId
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish balance updated event");
        }
    }
}
