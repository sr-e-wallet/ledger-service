using Ledger.Domain.Common;

namespace Ledger.Domain.Entities;

public class AccountBalance : Entity
{
    public Guid AccountId { get; private set; }
    public decimal CurrentBalance { get; private set; }
    public decimal AvailableBalance { get; private set; }
    public decimal HoldAmount { get; private set; }
    public string Currency { get; private set; }

    private AccountBalance() 
    { 
        Currency = string.Empty;
    }

    public AccountBalance(Guid accountId, decimal currentBalance, decimal availableBalance, decimal holdAmount, string currency)
    {
        if (accountId == Guid.Empty)
            throw new ArgumentException("AccountId cannot be empty", nameof(accountId));

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be empty", nameof(currency));

        AccountId = accountId;
        CurrentBalance = currentBalance;
        AvailableBalance = availableBalance;
        HoldAmount = holdAmount;
        Currency = currency.ToUpperInvariant();
    }

    public void UpdateBalance(decimal currentBalance, decimal availableBalance, decimal holdAmount)
    {
        CurrentBalance = currentBalance;
        AvailableBalance = availableBalance;
        HoldAmount = holdAmount;
        UpdatedAt = DateTime.UtcNow;
    }
}
