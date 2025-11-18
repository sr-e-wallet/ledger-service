using MediatR;
using Ledger.Application.Common;
using Ledger.Domain.Repositories;

namespace Ledger.Application.Queries.Accounts;

public class GetAccountQueryHandler : IRequestHandler<GetAccountQuery, Result<AccountDto>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAccountQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<AccountDto>> Handle(GetAccountQuery request, CancellationToken cancellationToken)
    {
        var account = await _unitOfWork.Accounts.GetByIdAsync(request.AccountId, cancellationToken);

        if (account == null)
            return Result<AccountDto>.Failure("Account not found");

        var dto = new AccountDto(
            account.Id,
            account.UserId,
            account.AccountType.ToString(),
            account.Balance.CurrentBalance,
            account.Balance.AvailableBalance,
            account.Currency,
            account.IsActive,
            account.CreatedAt
        );

        return Result<AccountDto>.Success(dto);
    }
}
