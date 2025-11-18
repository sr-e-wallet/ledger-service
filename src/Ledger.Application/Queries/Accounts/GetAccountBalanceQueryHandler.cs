using MediatR;
using Ledger.Application.Common;
using Ledger.Domain.Repositories;

namespace Ledger.Application.Queries.Accounts;

public class GetAccountBalanceQueryHandler : IRequestHandler<GetAccountBalanceQuery, Result<BalanceDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAccountBalanceQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<BalanceDto>> Handle(GetAccountBalanceQuery request, CancellationToken cancellationToken)
    {
        var account = await _unitOfWork.Accounts.GetByIdAsync(request.AccountId, cancellationToken);

        if (account == null)
            return Result<BalanceDto>.Failure("Account not found");

        var dto = new BalanceDto(
            account.Id,
            account.Balance.CurrentBalance,
            account.Balance.AvailableBalance,
            account.Balance.HoldAmount,
            account.Currency,
            DateTime.UtcNow
        );

        return Result<BalanceDto>.Success(dto);
    }
}
