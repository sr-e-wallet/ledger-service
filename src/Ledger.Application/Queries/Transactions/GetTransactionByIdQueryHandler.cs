using MediatR;
using Ledger.Application.Common;
using Ledger.Domain.Repositories;

namespace Ledger.Application.Queries.Transactions;

public class GetTransactionByIdQueryHandler : IRequestHandler<GetTransactionByIdQuery, Result<TransactionDetailDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTransactionByIdQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TransactionDetailDto>> Handle(GetTransactionByIdQuery request, CancellationToken cancellationToken)
    {
        var transaction = await _unitOfWork.Transactions.GetByIdAsync(request.TransactionId, cancellationToken);

        if (transaction == null)
            return Result<TransactionDetailDto>.Failure("Transaction not found");

        var ledgerEntries = await _unitOfWork.LedgerEntries.GetByTransactionIdAsync(transaction.Id, cancellationToken);

        var dto = new TransactionDetailDto(
            transaction.Id,
            transaction.Type.ToString(),
            transaction.Status.ToString(),
            transaction.Amount.Amount,
            transaction.Amount.Currency,
            transaction.SourceAccountId,
            transaction.DestinationAccountId,
            transaction.Description,
            transaction.ReferenceId,
            transaction.CreatedAt,
            transaction.CompletedAt,
            ledgerEntries.Select(e => new LedgerEntryDto(
                e.Id,
                e.AccountId,
                e.EntryType.ToString(),
                e.Amount,
                e.Currency,
                e.BalanceAfter,
                e.CreatedAt
            )).ToList()
        );

        return Result<TransactionDetailDto>.Success(dto);
    }
}
