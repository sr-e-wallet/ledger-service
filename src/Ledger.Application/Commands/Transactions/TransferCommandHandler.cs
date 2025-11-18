using MediatR;
using Ledger.Application.Common;
using Ledger.Domain.Entities;
using Ledger.Domain.Enums;
using Ledger.Domain.Repositories;
using Ledger.Domain.ValueObjects;

namespace Ledger.Application.Commands.Transactions;

public class TransferCommandHandler : IRequestHandler<TransferCommand, Result<TransactionResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public TransferCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TransactionResponse>> Handle(TransferCommand request, CancellationToken cancellationToken)
    {
        try
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);

            // Validate accounts exist
            var sourceAccount = await _unitOfWork.Accounts.GetByIdAsync(request.SourceAccountId, cancellationToken);
            if (sourceAccount == null)
                return Result<TransactionResponse>.Failure("Source account not found");

            var destinationAccount = await _unitOfWork.Accounts.GetByIdAsync(request.DestinationAccountId, cancellationToken);
            if (destinationAccount == null)
                return Result<TransactionResponse>.Failure("Destination account not found");

            // Validate currency
            if (sourceAccount.Currency != request.Currency || destinationAccount.Currency != request.Currency)
                return Result<TransactionResponse>.Failure("Currency mismatch");

            // Create transaction
            var money = new Money(request.Amount, request.Currency);
            var transaction = new Transaction(
                TransactionType.TRANSFER,
                money,
                request.SourceAccountId,
                request.DestinationAccountId,
                request.Description,
                request.ReferenceId
            );

            // Debit source account
            sourceAccount.Debit(request.Amount, transaction.Id);

            // Credit destination account
            destinationAccount.Credit(request.Amount, transaction.Id);

            // Create ledger entries
            var debitEntry = new LedgerEntry(
                transaction.Id,
                sourceAccount.Id,
                EntryType.DEBIT,
                request.Amount,
                request.Currency,
                sourceAccount.Balance.CurrentBalance,
                $"Transfer to {destinationAccount.Id}"
            );

            var creditEntry = new LedgerEntry(
                transaction.Id,
                destinationAccount.Id,
                EntryType.CREDIT,
                request.Amount,
                request.Currency,
                destinationAccount.Balance.CurrentBalance,
                $"Transfer from {sourceAccount.Id}"
            );

            transaction.AddLedgerEntry(debitEntry);
            transaction.AddLedgerEntry(creditEntry);
            transaction.Complete();

            // Save all changes
            await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
            await _unitOfWork.LedgerEntries.AddRangeAsync(new[] { debitEntry, creditEntry }, cancellationToken);
            await _unitOfWork.Accounts.UpdateAsync(sourceAccount, cancellationToken);
            await _unitOfWork.Accounts.UpdateAsync(destinationAccount, cancellationToken);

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
            return Result<TransactionResponse>.Failure($"Transfer failed: {ex.Message}");
        }
    }
}
