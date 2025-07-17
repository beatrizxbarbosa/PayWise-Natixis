using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PayWise.Server.Models;

public partial class PayWiseContext : DbContext
{
    public PayWiseContext()
    {
    }

    public PayWiseContext(DbContextOptions<PayWiseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bank> Banks { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserBank> UserBanks { get; set; }

    public virtual DbSet<Wallet> Wallets { get; set; }

    /* protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=PC\\SQLEXPRESS;Database=PayWise;Trusted_Connection=True;TrustServerCertificate=True;"); */

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bank>(entity =>
        {
            entity.HasKey(e => e.BankId).HasName("PK__Bank__E710188CBC1BD09E");
            entity.ToTable("Bank");
            entity.Property(e => e.BankId).HasColumnName("bankId");
            entity.Property(e => e.BankLocation)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("bankLocation");
            entity.Property(e => e.BankName)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("bankName");
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("phone");
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(e => e.NotificationId).HasName("PK__Notifica__4BA5CEA96021B4A0");

            entity.Property(e => e.NotificationId).HasColumnName("notificationId");
            entity.Property(e => e.NotificationDate).HasColumnName("notificationDate");
            entity.Property(e => e.NotificationMessage)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("notificationMessage");
            entity.Property(e => e.NotificationStatus).HasColumnName("notificationStatus");
            entity.Property(e => e.NotificationType)
                .HasConversion<int>()
                .HasColumnName("notificationType");
            entity.Property(e => e.UserId).HasColumnName("userId");
            entity.HasOne(d => d.User).WithMany(p => p.Notifications)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Notificat__userI__5AEE82B9");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.TransactionId).HasName("PK__Transact__9B57CF7228351867");

            entity.Property(e => e.TransactionId).HasColumnName("transactionId");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.PaymentDate).HasColumnName("paymentDate");
            entity.Property(e => e.TransactionDate).HasColumnName("transactionDate");
            entity.Property(e => e.TransactionType)
                .HasConversion<int>()
                .HasColumnName("transactionType");
            entity.Property(e => e.WalletId).HasColumnName("walletId");
            entity.HasOne(d => d.Wallet).WithMany(p => p.Transactions)
                .HasForeignKey(d => d.WalletId)
                .HasConstraintName("FK__Transacti__walle__6383C8BA");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__CB9A1CFF5E05A6B3");
            entity.HasIndex(e => e.Email, "UQ__Users__AB6E61644BE28ACA").IsUnique();
            entity.HasIndex(e => e.Phone, "UQ__Users__B43B145F5E601E4D").IsUnique();
            entity.Property(e => e.UserId).HasColumnName("userId");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("passwordHash");
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("phone");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("userName");
            entity.Property(e => e.UserRole)
                .HasConversion<int>()
                .HasColumnName("userRole");
            entity.Property(e => e.UserStatus)
                .HasConversion<int>()
                .HasColumnName("userStatus");
        });

        modelBuilder.Entity<UserBank>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.BankId }).HasName("pk_UserBank");
            entity.ToTable("UserBank");
            entity.Property(e => e.UserId).HasColumnName("userId");
            entity.Property(e => e.BankId).HasColumnName("bankId");
            entity.Property(e => e.CreationDate).HasColumnName("creationDate");
            entity.Property(e => e.IsMainAccount).HasColumnName("isMainAccount");
            entity.HasOne(d => d.Bank).WithMany(p => p.UserBanks)
                .HasForeignKey(d => d.BankId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserBank__bankId__68487DD7");
            entity.HasOne(d => d.User).WithMany(p => p.UserBanks)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserBank__userId__6754599E");
        });

        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasKey(e => e.WalletId).HasName("PK__Wallet__3785C870B649CBDC");

            entity.ToTable("Wallet");

            entity.Property(e => e.WalletId).HasColumnName("walletId");
            entity.Property(e => e.Balance)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("balance");
            entity.Property(e => e.UserId).HasColumnName("userId");

            entity.HasOne(d => d.User).WithMany(p => p.Wallets)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Wallet__userId__5DCAEF64");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
