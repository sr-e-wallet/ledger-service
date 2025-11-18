using MediatR;
using Ledger.Application.Common;

namespace Ledger.Application.Queries.Transactions;

public record GetTransactionHistoryQuery(
    Guid AccountId,
    int PageNumber = 1,
    int PageSize = 50
) : IRequest<Result<TransactionHistoryDto>>;

public record TransactionHistoryDto(
    Guid AccountId,
    int PageNumber,
    int PageSize,
    int TotalCount,
    List<TransactionSummaryDto> Transactions
);

public record TransactionSummaryDto(
    Guid Id,
    string Type,
    string Status,
    decimal Amount,
    string Currency,
    string Direction,
    DateTime CreatedAt
);
