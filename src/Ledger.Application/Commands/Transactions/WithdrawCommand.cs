using MediatR;
using Ledger.Application.Common;

namespace Ledger.Application.Commands.Transactions;

public record WithdrawCommand(
    Guid SourceAccountId,
    decimal Amount,
    string Currency,
    string? Description = null,
    string? ReferenceId = null
) : IRequest<Result<TransactionResponse>>;
