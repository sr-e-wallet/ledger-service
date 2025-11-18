using MediatR;
using Ledger.Application.Common;
using Ledger.Domain.Entities;
using Ledger.Domain.Enums;
using Ledger.Domain.Repositories;
using Ledger.Domain.ValueObjects;

namespace Ledger.Application.Commands.Transactions;

public class DepositCommandHandler : IRequestHandler<DepositCommand, Result<TransactionResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DepositCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TransactionResponse>> Handle(DepositCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            // Validate account exists
            var account = await _unitOfWork.Accounts.GetByIdAsync(request.DestinationAccountId, cancellationToken);
            if (account == null)
                return Result<TransactionResponse>.Failure("Account not found");

            if (account.Currency != request.Currency)
                return Result<TransactionResponse>.Failure("Currency mismatch");

            // Create transaction
            var money = new Money(request.Amount, request.Currency);
            var transaction = new Transaction(
                TransactionType.DEPOSIT,
                money,
                null,
                request.DestinationAccountId,
                request.Description,
                request.ReferenceId
            );

            // Credit account
            account.Credit(request.Amount, transaction.Id);

            // Create ledger entry
            var creditEntry = new LedgerEntry(
                transaction.Id,
                account.Id,
                EntryType.CREDIT,
                request.Amount,
                request.Currency,
                account.Balance.CurrentBalance,
                request.Description ?? "Deposit"
            );

            transaction.AddLedgerEntry(creditEntry);
            transaction.Complete();

            // Save changes
            await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
            await _unitOfWork.LedgerEntries.AddAsync(creditEntry, cancellationToken);
            await _unitOfWork.Accounts.UpdateAsync(account, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            var response = new TransactionResponse(
                transaction.Id,
                transaction.Type.ToString(),
                transaction.Status.ToString(),
                transaction.Amount.Amount,
                transaction.Amount.Currency,
                transaction.SourceAccountId,
                transaction.DestinationAccountId,
                transaction.CreatedAt
            );

            return Result<TransactionResponse>.Success(response);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            return Result<TransactionResponse>.Failure($"Deposit failed: {ex.Message}");
        }
    }
}
