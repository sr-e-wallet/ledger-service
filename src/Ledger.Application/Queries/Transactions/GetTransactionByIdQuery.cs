using MediatR;
using Ledger.Application.Common;

namespace Ledger.Application.Queries.Transactions;

public record GetTransactionByIdQuery(Guid TransactionId) : IRequest<Result<TransactionDetailDto>>;

public record TransactionDetailDto(
    Guid Id,
    string Type,
    string Status,
    decimal Amount,
    string Currency,
    Guid? SourceAccountId,
    Guid? DestinationAccountId,
    string? Description,
    string? ReferenceId,
    DateTime CreatedAt,
    DateTime? CompletedAt,
    List<LedgerEntryDto> LedgerEntries
);

public record LedgerEntryDto(
    Guid Id,
    Guid AccountId,
    string EntryType,
    decimal Amount,
    string Currency,
    decimal BalanceAfter,
    DateTime CreatedAt
);
