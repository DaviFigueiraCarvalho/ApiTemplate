using ApiTemplate.Domain.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiTemplate.Infrastructure.Persistence.Configurations;

public sealed class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder.ToTable("wallet_transactions");
        builder.HasKey(transaction => transaction.Id);

        builder.Property(transaction => transaction.WalletAccountId)
            .IsRequired();

        builder.HasIndex(transaction => transaction.WalletAccountId);

        builder.HasOne<WalletAccount>()
            .WithMany()
            .HasForeignKey(transaction => transaction.WalletAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(transaction => transaction.Type)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(transaction => transaction.SignedAmount)
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(transaction => transaction.BalanceAfter)
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(transaction => transaction.ReferenceId)
            .HasMaxLength(100);

        builder.Property(transaction => transaction.Description)
            .HasMaxLength(500);

        builder.Property(transaction => transaction.CreatedAtUtc)
            .IsRequired();

        builder.Property(transaction => transaction.UpdatedAtUtc)
            .IsRequired();
    }
}
