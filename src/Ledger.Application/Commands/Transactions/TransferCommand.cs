using MediatR;
using Ledger.Application.Common;

namespace Ledger.Application.Commands.Transactions;

public record TransferCommand(
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    string Currency,
    string? Description = null,
    string? ReferenceId = null
) : IRequest<Result<TransactionResponse>>;

public record TransactionResponse(
    Guid TransactionId,
    string Type,
    string Status,
    decimal Amount,
    string Currency,
    Guid? SourceAccountId,
    Guid? DestinationAccountId,
    DateTime CreatedAt
);
