using MediatR;
using Ledger.Application.Common;

namespace Ledger.Application.Queries.Accounts;

public record GetAccountBalanceQuery(Guid AccountId) : IRequest<Result<BalanceDto>>;

public record BalanceDto(
    Guid AccountId,
    decimal CurrentBalance,
    decimal AvailableBalance,
    decimal HoldAmount,
    string Currency,
    DateTime AsOfDate
);
