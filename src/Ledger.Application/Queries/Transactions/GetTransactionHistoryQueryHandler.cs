using MediatR;
using Ledger.Application.Common;
using Ledger.Domain.Repositories;

namespace Ledger.Application.Queries.Transactions;

public class GetTransactionHistoryQueryHandler : IRequestHandler<GetTransactionHistoryQuery, Result<TransactionHistoryDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetTransactionHistoryQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TransactionHistoryDto>> Handle(GetTransactionHistoryQuery request, CancellationToken cancellationToken)
    {
        var account = await _unitOfWork.Accounts.GetByIdAsync(request.AccountId, cancellationToken);
        if (account == null)
            return Result<TransactionHistoryDto>.Failure("Account not found");

        var transactions = await _unitOfWork.Transactions.GetByAccountIdAsync(
            request.AccountId,
            request.PageSize,
            cancellationToken
        );

        var summaries = transactions.Select(t =>
        {
            var direction = t.DestinationAccountId == request.AccountId ? "CREDIT" : "DEBIT";
            return new TransactionSummaryDto(
                t.Id,
                t.Type.ToString(),
                t.Status.ToString(),
                t.Amount.Amount,
                t.Amount.Currency,
                direction,
                t.CreatedAt
            );
        }).ToList();

        var dto = new TransactionHistoryDto(
            request.AccountId,
            request.PageNumber,
            request.PageSize,
            summaries.Count,
            summaries
        );

        return Result<TransactionHistoryDto>.Success(dto);
    }
}
