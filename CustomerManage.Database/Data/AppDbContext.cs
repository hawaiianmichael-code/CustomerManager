using System;
using CustomerManage.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerManage.Database.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customer { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customer");

                entity.HasKey(e => e.CustomerId).HasName("PK_Customer");

                entity.Property(e => e.FirstName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.LastName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.Email)
                      .IsRequired()
                      .HasMaxLength(254);

                entity.HasIndex(e => e.Email)
                      .IsUnique()
                      .HasDatabaseName("UQ_Customer_Email");

                entity.Property(e => e.Phone)
                      .HasMaxLength(20);

                entity.Property(e => e.CompanyName)
                      .HasMaxLength(200);

                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);

                entity.Property(e => e.CreatedAt)
                      .HasColumnType("datetime2(3)")
                      .HasDefaultValueSql("SYSUTCDATETIME()");

                entity.Property(e => e.ModifiedAt)
                      .HasColumnType("datetime2(3)");

                entity.HasIndex(e => new { e.LastName, e.FirstName })
                      .HasDatabaseName("IX_Customer_LastName_FirstName");

                entity.HasIndex(e => e.IsActive)
                      .HasDatabaseName("IX_Customer_IsActive");
            });
        }
    }
}
