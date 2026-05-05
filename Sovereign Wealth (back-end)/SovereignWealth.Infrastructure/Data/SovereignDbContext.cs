using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SovereignWealth.Domain.Entities;

namespace SovereignWealth.Infrastructure.Data
{
    public class SovereignDbContext : IdentityDbContext<IdentityUser>
    {
        public SovereignDbContext(DbContextOptions<SovereignDbContext> options) : base(options)
        {
        }

        public DbSet<FinancialGoal> FinancialGoals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FinancialGoal>(entity =>
            {
                entity.HasMany(g => g.Milestones)
                      .WithOne()
                      .OnDelete(DeleteBehavior.Cascade);

                entity.OwnsOne(g => g.TargetAmount, money =>
                {
                    money.Property(m => m.Amount).HasColumnName("TargetAmount");
                    money.Property(m => m.Currency).HasColumnName("TargetCurrency");
                });

                entity.OwnsOne(g => g.CurrentAmount, money =>
                {
                    money.Property(m => m.Amount).HasColumnName("CurrentAmount");
                    money.Property(m => m.Currency).HasColumnName("CurrentCurrency");
                });
            });

            modelBuilder.Entity<Milestone>(entity =>
            {
                entity.HasKey(m => m.Id);

                entity.OwnsOne(m => m.TargetAmount, money =>
                {
                    money.Property(m => m.Amount).HasColumnName("TargetAmount");
                    money.Property(m => m.Currency).HasColumnName("Currency");
                });
            });
        }
    }
}