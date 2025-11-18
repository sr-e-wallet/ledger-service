using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ledger.Domain.Entities;

namespace Ledger.Infrastructure.Persistence.Configurations;

public class AccountBalanceConfiguration : IEntityTypeConfiguration<AccountBalance>
{
    public void Configure(EntityTypeBuilder<AccountBalance> builder)
    {
        builder.ToTable("account_balances");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(b => b.AccountId)
            .HasColumnName("account_id")
            .IsRequired();

        builder.Property(b => b.CurrentBalance)
            .HasColumnName("current_balance")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(b => b.AvailableBalance)
            .HasColumnName("available_balance")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(b => b.HoldAmount)
            .HasColumnName("hold_amount")
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(b => b.Currency)
            .HasColumnName("currency")
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(b => b.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(b => b.UpdatedAt)
            .HasColumnName("updated_at");

        builder.HasIndex(b => b.AccountId)
            .IsUnique();
    }
}
