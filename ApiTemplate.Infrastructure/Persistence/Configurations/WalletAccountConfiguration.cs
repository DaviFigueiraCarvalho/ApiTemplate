using ApiTemplate.Domain.Identity;
using ApiTemplate.Domain.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiTemplate.Infrastructure.Persistence.Configurations;

public sealed class WalletAccountConfiguration : IEntityTypeConfiguration<WalletAccount>
{
    public void Configure(EntityTypeBuilder<WalletAccount> builder)
    {
        builder.ToTable("wallet_accounts");
        builder.HasKey(account => account.Id);

        builder.Property(account => account.UserId)
            .IsRequired();

        builder.HasIndex(account => account.UserId)
            .IsUnique();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(account => account.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(account => account.Balance)
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(account => account.CreatedAtUtc)
            .IsRequired();

        builder.Property(account => account.UpdatedAtUtc)
            .IsRequired();

        // Npgsql maps this to the hidden `xmin` system column, giving optimistic concurrency
        // on the balance without an extra column; WalletService retries on conflict.
        builder.UseXminAsConcurrencyToken();
    }
}
