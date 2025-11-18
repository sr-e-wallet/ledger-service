using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ledger.Domain.Entities;
using Ledger.Domain.Enums;
using Ledger.Domain.ValueObjects;

namespace Ledger.Infrastructure.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("accounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(a => a.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(a => a.AccountType)
            .HasColumnName("account_type")
            .HasConversion<string>()
            .IsRequired();

        builder.Property(a => a.Currency)
            .HasColumnName("currency")
            .HasMaxLength(3)
            .IsRequired();

        builder.Property(a => a.IsActive)
            .HasColumnName("is_active")
            .IsRequired();

        builder.Property(a => a.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(a => a.UpdatedAt)
            .HasColumnName("updated_at");

        builder.OwnsOne(a => a.Balance, balance =>
        {
            balance.Property(b => b.CurrentBalance)
                .HasColumnName("current_balance")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            balance.Property(b => b.AvailableBalance)
                .HasColumnName("available_balance")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            balance.Property(b => b.HoldAmount)
                .HasColumnName("hold_amount")
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            balance.Property(b => b.Currency)
                .HasColumnName("balance_currency")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.HasIndex(a => a.UserId)
            .IsUnique();

        builder.HasIndex(a => new { a.AccountType, a.IsActive });

        builder.Ignore(a => a.DomainEvents);
    }
}
