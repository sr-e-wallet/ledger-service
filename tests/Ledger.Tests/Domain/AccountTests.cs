using Xunit;
using FluentAssertions;
using Ledger.Domain.Entities;
using Ledger.Domain.Enums;
using Ledger.Domain.ValueObjects;

namespace Ledger.Tests.Domain;

public class AccountTests
{
    [Fact]
    public void CreateAccount_ShouldInitializeWithZeroBalance()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var accountType = AccountType.USER;
        var currency = "USD";

        // Act
        var account = new Account(userId, accountType, currency);

        // Assert
        account.UserId.Should().Be(userId);
        account.AccountType.Should().Be(accountType);
        account.Currency.Should().Be(currency);
        account.Balance.CurrentBalance.Should().Be(0);
        account.Balance.AvailableBalance.Should().Be(0);
        account.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Credit_ShouldIncreaseBalance()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), AccountType.USER, "USD");
        var transactionId = Guid.NewGuid();
        var amount = 100m;

        // Act
        account.Credit(amount, transactionId);

        // Assert
        account.Balance.CurrentBalance.Should().Be(amount);
        account.Balance.AvailableBalance.Should().Be(amount);
    }

    [Fact]
    public void Debit_ShouldDecreaseBalance()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), AccountType.USER, "USD");
        var transactionId = Guid.NewGuid();
        account.Credit(100m, transactionId);

        // Act
        account.Debit(50m, transactionId);

        // Assert
        account.Balance.CurrentBalance.Should().Be(50m);
        account.Balance.AvailableBalance.Should().Be(50m);
    }

    [Fact]
    public void Debit_WithInsufficientBalance_ShouldThrowException()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), AccountType.USER, "USD");
        var transactionId = Guid.NewGuid();
        account.Credit(50m, transactionId);

        // Act & Assert
        var act = () => account.Debit(100m, transactionId);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Insufficient available balance*");
    }

    [Fact]
    public void Hold_ShouldReduceAvailableBalance()
    {
        // Arrange
        var account = new Account(Guid.NewGuid(), AccountType.USER, "USD");
        var transactionId = Guid.NewGuid();
        account.Credit(100m, transactionId);

        // Act
        account.Hold(30m);

        // Assert
        account.Balance.CurrentBalance.Should().Be(100m);
        account.Balance.AvailableBalance.Should().Be(70m);
        account.Balance.HoldAmount.Should().Be(30m);
    }
}
