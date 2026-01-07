using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LeaveBalenceFatoryPatternPOC.Models;
using Microsoft.EntityFrameworkCore;
namespace LeaveBalenceFatoryPatternPOC.Data
{


    public class LeaveDbContext : DbContext
    {
        public LeaveDbContext(DbContextOptions<LeaveDbContext> options)
            : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveBalance>(entity =>
            {
                entity.Property(x => x.Acquired)
                      .HasPrecision(18, 2);

                entity.Property(x => x.Consumed)
                      .HasPrecision(18, 2);

                entity.Property(x => x.CarriedForward)
                      .HasPrecision(18, 2);
            });

            modelBuilder.Entity<LeaveRule>(entity =>
            {
                entity.Property(x => x.MonthlyAccrual)
                      .HasPrecision(18, 2);

                entity.Property(x => x.YearlyCarryForwardLimit)
                      .HasPrecision(18, 2);
            });
        }

        public DbSet<LeaveRule> LeaveRules => Set<LeaveRule>();
        public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    }


}
