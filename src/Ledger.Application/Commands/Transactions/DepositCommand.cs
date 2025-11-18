using MediatR;
using Ledger.Application.Common;

namespace Ledger.Application.Commands.Transactions;

public record DepositCommand(
    Guid DestinationAccountId,
    decimal Amount,
    string Currency,
    string? Description = null,
    string? ReferenceId = null
) : IRequest<Result<TransactionResponse>>;
