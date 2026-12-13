using System;
using System.Collections.Generic;
using System.Text;
using SpendWiseApp.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace SpendWiseApp.Data
{
    public class AppDBContext : DbContext
    {
        public DbSet<CategoryEntity> Categories { get; set; }
        public DbSet<TransactionEntity> Transactions { get; set; }
        public DbSet<BudgetEntity> Budgets { get; set; }
        
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category
            modelBuilder.Entity<CategoryEntity>(entity =>
            {
                entity.ToTable("Categories", table => table.HasCheckConstraint("CK_Categories_Type", "Type IN ('Income', 'Expense')"));
                entity.HasKey(c => c.Id);
                entity.Property(c => c.CategoryName).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Type).IsRequired().HasConversion<string>();
                entity.Property(c => c.Icon).IsRequired().HasMaxLength(50).HasDefaultValue("wallet-cards");
                entity.HasIndex(c => new { c.CategoryName, c.Type }).IsUnique();
            });

            // Transaction
            modelBuilder.Entity<TransactionEntity>(entity =>
            {
                entity.ToTable("Transactions", table => table.HasCheckConstraint("CK_Transactions_Amount_Positive", "Amount > 0"));
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Title).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Amount).IsRequired();
                entity.Property(t => t.Date).IsRequired();
                entity.Property(t => t.CategoryId).IsRequired();
                entity.Property(t => t.Description).HasMaxLength(500).IsRequired(false);
                entity.HasOne(t => t.Category)
                      .WithMany(c => c.Transactions)
                      .HasForeignKey(t => t.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Budget
            modelBuilder.Entity<BudgetEntity>(entity =>
            {
                entity.ToTable("Budgets", table =>
                {
                    table.HasCheckConstraint("CK_Budgets_Amount_Positive", "Amount > 0");
                    table.HasCheckConstraint("CK_Budgets_Month_Range", "Month BETWEEN 1 AND 12");
                });
                entity.HasKey(b => b.Id);
                entity.Property(b => b.Title).IsRequired();
                entity.Property(b => b.Amount).IsRequired();
                entity.Property(b => b.Month).IsRequired();
                entity.Property(b => b.Year).IsRequired();
                entity.HasOne(t => t.category)
                      .WithMany(c => c.Budgets)
                      .HasForeignKey(b => b.CategoryId)
                      .IsRequired(false)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(b => new { b.CategoryId, b.Month, b.Year })
                      .IsUnique()
                      .HasFilter("\"CategoryId\" IS NOT NULL");
                entity.HasIndex(b => new { b.Month, b.Year })
                      .IsUnique()
                      .HasFilter("\"CategoryId\" IS NULL");
            });
        }
    }
}
