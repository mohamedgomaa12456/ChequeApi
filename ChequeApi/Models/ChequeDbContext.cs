using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChequeApi.Models
{
    public partial class ChequeDbContext : IdentityDbContext<ApplicationUser>
    {
        public ChequeDbContext(DbContextOptions<ChequeDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Cheque> Cheques { get; set; }
        public virtual DbSet<Beneficiary> Beneficiaries { get; set; }
        public virtual DbSet<Purpose> Purposes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ جدول Cheque
            modelBuilder.Entity<Cheque>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AmountNumeric).HasColumnType("decimal(18,2)");
                entity.Property(e => e.AmountText).HasMaxLength(500);
                entity.Property(e => e.ChequePurpose).HasMaxLength(200);
                entity.Property(e => e.PayeeName).HasMaxLength(200);
                entity.Property(e => e.BankType).HasMaxLength(100);
                entity.Property(e => e.UserName).HasMaxLength(200);
                entity.Property(e => e.Notes).HasMaxLength(500);
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("(getdate())")
                    .HasColumnType("datetime");
            });

            // ✅ جدول Beneficiary
            modelBuilder.Entity<Beneficiary>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(200);
            });

            // ✅ جدول Purpose
            modelBuilder.Entity<Purpose>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Description).HasMaxLength(200);
            });
        }
    }
}
