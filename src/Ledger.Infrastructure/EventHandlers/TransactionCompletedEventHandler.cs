using MediatR;
using Ledger.Domain.Events;
using Ledger.Infrastructure.Messaging;
using Ledger.Infrastructure.Messaging.Events;
using Microsoft.Extensions.Logging;

namespace Ledger.Infrastructure.EventHandlers;

public class TransactionCompletedEventHandler : INotificationHandler<TransactionCompletedEvent>
{
    private readonly IEventPublisher _eventPublisher;
    private readonly ILogger<TransactionCompletedEventHandler> _logger;

    public TransactionCompletedEventHandler(
        IEventPublisher eventPublisher,
        ILogger<TransactionCompletedEventHandler> logger)
    {
        _eventPublisher = eventPublisher;
        _logger = logger;
    }

    public async Task Handle(TransactionCompletedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var kafkaEvent = new LedgerTransactionCompletedEvent
            {
                TransactionId = notification.TransactionId,
                Type = notification.Type.ToString(),
                Amount = notification.Amount,
                Currency = notification.Currency,
                SourceAccountId = notification.SourceAccountId,
                DestinationAccountId = notification.DestinationAccountId,
                CompletedAt = notification.OccurredOn
            };

            await _eventPublisher.PublishAsync("ledger.transaction.completed", kafkaEvent, cancellationToken);

            _logger.LogInformation(
                "Published transaction completed event for transaction {TransactionId}",
                notification.TransactionId
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish transaction completed event");
        }
    }
}
