using MediatR;
using Ledger.Application.Common;

namespace Ledger.Application.Queries.Accounts;

public record GetAccountQuery(Guid AccountId) : IRequest<Result<AccountDto>>;

public record AccountDto(
    Guid Id,
    Guid UserId,
    string AccountType,
    decimal CurrentBalance,
    decimal AvailableBalance,
    string Currency,
    bool IsActive,
    DateTime CreatedAt
);
