using Xunit;
using FluentAssertions;
using Moq;
using Ledger.Application.Commands.Transactions;
using Ledger.Domain.Repositories;
using Ledger.Domain.Entities;
using Ledger.Domain.Enums;

namespace Ledger.Tests.Application;

public class TransferCommandHandlerTests
{
    [Fact]
    public async Task Handle_WithValidAccounts_ShouldCompleteTransfer()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockAccountRepo = new Mock<IAccountRepository>();
        var mockTransactionRepo = new Mock<ITransactionRepository>();
        var mockLedgerEntryRepo = new Mock<ILedgerEntryRepository>();

        var sourceAccount = new Account(Guid.NewGuid(), AccountType.USER, "USD");
        sourceAccount.Credit(1000m, Guid.NewGuid());
        
        var destAccount = new Account(Guid.NewGuid(), AccountType.USER, "USD");

        mockAccountRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync((Guid id, CancellationToken _) =>
                id == sourceAccount.Id ? sourceAccount : destAccount);

        mockUnitOfWork.Setup(x => x.Accounts).Returns(mockAccountRepo.Object);
        mockUnitOfWork.Setup(x => x.Transactions).Returns(mockTransactionRepo.Object);
        mockUnitOfWork.Setup(x => x.LedgerEntries).Returns(mockLedgerEntryRepo.Object);
        mockUnitOfWork.Setup(x => x.SaveChangesAsync(default)).ReturnsAsync(1);

        var handler = new TransferCommandHandler(mockUnitOfWork.Object);
        var command = new TransferCommand(
            sourceAccount.Id,
            destAccount.Id,
            100m,
            "USD"
        );

        // Act
        var result = await handler.Handle(command, default);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Amount.Should().Be(100m);
    }

    [Fact]
    public async Task Handle_WithInsufficientBalance_ShouldFail()
    {
        // Arrange
        var mockUnitOfWork = new Mock<IUnitOfWork>();
        var mockAccountRepo = new Mock<IAccountRepository>();

        var sourceAccount = new Account(Guid.NewGuid(), AccountType.USER, "USD");
        sourceAccount.Credit(50m, Guid.NewGuid());
        
        var destAccount = new Account(Guid.NewGuid(), AccountType.USER, "USD");

        mockAccountRepo.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), default))
            .ReturnsAsync((Guid id, CancellationToken _) =>
                id == sourceAccount.Id ? sourceAccount : destAccount);

        mockUnitOfWork.Setup(x => x.Accounts).Returns(mockAccountRepo.Object);
        mockUnitOfWork.Setup(x => x.BeginTransactionAsync(default)).Returns(Task.CompletedTask);
        mockUnitOfWork.Setup(x => x.RollbackTransactionAsync(default)).Returns(Task.CompletedTask);

        var handler = new TransferCommandHandler(mockUnitOfWork.Object);
        var command = new TransferCommand(
            sourceAccount.Id,
            destAccount.Id,
            100m,
            "USD"
        );

        // Act
        var result = await handler.Handle(command, default);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("failed");
    }
}
