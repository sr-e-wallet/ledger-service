using Xunit;
using FluentAssertions;
using Ledger.Domain.Entities;
using Ledger.Domain.Enums;
using Ledger.Domain.ValueObjects;

namespace Ledger.Tests.Domain;

public class TransactionTests
{
    [Fact]
    public void CreateTransaction_ShouldInitializeWithPendingStatus()
    {
        // Arrange
        var money = new Money(100m, "USD");
        var sourceAccountId = Guid.NewGuid();
        var destinationAccountId = Guid.NewGuid();

        // Act
        var transaction = new Transaction(
            TransactionType.TRANSFER,
            money,
            sourceAccountId,
            destinationAccountId
        );

        // Assert
        transaction.Type.Should().Be(TransactionType.TRANSFER);
        transaction.Status.Should().Be(TransactionStatus.PENDING);
        transaction.Amount.Amount.Should().Be(100m);
        transaction.Amount.Currency.Should().Be("USD");
    }

    [Fact]
    public void Complete_WithBalancedEntries_ShouldSucceed()
    {
        // Arrange
        var money = new Money(100m, "USD");
        var sourceAccountId = Guid.NewGuid();
        var destinationAccountId = Guid.NewGuid();
        var transaction = new Transaction(
            TransactionType.TRANSFER,
            money,
            sourceAccountId,
            destinationAccountId
        );

        var debitEntry = new LedgerEntry(
            transaction.Id,
            sourceAccountId,
            EntryType.DEBIT,
            100m,
            "USD",
            900m
        );

        var creditEntry = new LedgerEntry(
            transaction.Id,
            destinationAccountId,
            EntryType.CREDIT,
            100m,
            "USD",
            1100m
        );

        transaction.AddLedgerEntry(debitEntry);
        transaction.AddLedgerEntry(creditEntry);

        // Act
        transaction.Complete();

        // Assert
        transaction.Status.Should().Be(TransactionStatus.COMPLETED);
        transaction.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public void Complete_WithUnbalancedEntries_ShouldThrowException()
    {
        // Arrange
        var money = new Money(100m, "USD");
        var sourceAccountId = Guid.NewGuid();
        var destinationAccountId = Guid.NewGuid();
        var transaction = new Transaction(
            TransactionType.TRANSFER,
            money,
            sourceAccountId,
            destinationAccountId
        );

        var debitEntry = new LedgerEntry(
            transaction.Id,
            sourceAccountId,
            EntryType.DEBIT,
            100m,
            "USD",
            900m
        );

        var creditEntry = new LedgerEntry(
            transaction.Id,
            destinationAccountId,
            EntryType.CREDIT,
            50m,  // Unbalanced amount
            "USD",
            1050m
        );

        transaction.AddLedgerEntry(debitEntry);
        transaction.AddLedgerEntry(creditEntry);

        // Act & Assert
        var act = () => transaction.Complete();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*not balanced*");
    }

    [Fact]
    public void Fail_ShouldSetStatusToFailed()
    {
        // Arrange
        var money = new Money(100m, "USD");
        var transaction = new Transaction(
            TransactionType.DEPOSIT,
            money,
            null,
            Guid.NewGuid()
        );

        // Act
        transaction.Fail("Insufficient funds");

        // Assert
        transaction.Status.Should().Be(TransactionStatus.FAILED);
        transaction.Metadata.Should().Contain("failure_reason");
    }
}
