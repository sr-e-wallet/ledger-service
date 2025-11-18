using MediatR;
using Ledger.Application.Common;
using Ledger.Domain.Entities;
using Ledger.Domain.Enums;
using Ledger.Domain.Repositories;
using Ledger.Domain.ValueObjects;

namespace Ledger.Application.Commands.Transactions;

public class WithdrawCommandHandler : IRequestHandler<WithdrawCommand, Result<TransactionResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public WithdrawCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TransactionResponse>> Handle(WithdrawCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            // Validate account exists
            var account = await _unitOfWork.Accounts.GetByIdAsync(request.SourceAccountId, cancellationToken);
            if (account == null)
                return Result<TransactionResponse>.Failure("Account not found");

            if (account.Currency != request.Currency)
                return Result<TransactionResponse>.Failure("Currency mismatch");

            // Create transaction
            var money = new Money(request.Amount, request.Currency);
            var transaction = new Transaction(
                TransactionType.WITHDRAWAL,
                money,
                request.SourceAccountId,
                null,
                request.Description,
                request.ReferenceId
            );

            // Debit account
            account.Debit(request.Amount, transaction.Id);

            // Create ledger entry
            var debitEntry = new LedgerEntry(
                transaction.Id,
                account.Id,
                EntryType.DEBIT,
                request.Amount,
                request.Currency,
                account.Balance.CurrentBalance,
                request.Description ?? "Withdrawal"
            );

            transaction.AddLedgerEntry(debitEntry);
            transaction.Complete();

            // Save changes
            await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
            await _unitOfWork.LedgerEntries.AddAsync(debitEntry, cancellationToken);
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
            return Result<TransactionResponse>.Failure($"Withdrawal failed: {ex.Message}");
        }
    }
}
