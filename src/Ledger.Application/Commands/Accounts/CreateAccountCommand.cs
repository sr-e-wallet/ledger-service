using MediatR;
using Ledger.Application.Common;
using Ledger.Domain.Enums;

namespace Ledger.Application.Commands.Accounts;

public record CreateAccountCommand(
    Guid UserId,
    AccountType AccountType,
    string Currency
) : IRequest<Result<CreateAccountResponse>>;

public record CreateAccountResponse(
    Guid AccountId,
    Guid UserId,
    AccountType AccountType,
    string Currency,
    DateTime CreatedAt
);
