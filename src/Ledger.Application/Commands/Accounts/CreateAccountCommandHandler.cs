using MediatR;
using Ledger.Application.Common;
using Ledger.Domain.Entities;
using Ledger.Domain.Repositories;

namespace Ledger.Application.Commands.Accounts;

public class CreateAccountCommandHandler : IRequestHandler<CreateAccountCommand, Result<CreateAccountResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateAccountCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CreateAccountResponse>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Check if account already exists for this user
            var existingAccount = await _unitOfWork.Accounts.GetByUserIdAsync(request.UserId, cancellationToken);
            if (existingAccount != null)
            {
                return Result<CreateAccountResponse>.Failure("Account already exists for this user");
            }

            // Create new account
            var account = new Account(request.UserId, request.AccountType, request.Currency);

            // Save to database
            await _unitOfWork.Accounts.AddAsync(account, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new CreateAccountResponse(
                account.Id,
                account.UserId,
                account.AccountType,
                account.Currency,
                account.CreatedAt
            );

            return Result<CreateAccountResponse>.Success(response);
        }
        catch (Exception ex)
        {
            return Result<CreateAccountResponse>.Failure($"Failed to create account: {ex.Message}");
        }
    }
}
