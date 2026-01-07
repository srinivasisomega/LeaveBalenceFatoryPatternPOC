using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeaveBalenceFatoryPatternPOC.Data
{
   
        public class LeaveDbContextFactory
            : IDesignTimeDbContextFactory<LeaveDbContext>
        {
            public LeaveDbContext CreateDbContext(string[] args)
            {
                var configuration = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false)
                    .Build();

                var optionsBuilder = new DbContextOptionsBuilder<LeaveDbContext>();
                optionsBuilder.UseSqlServer(
                    configuration.GetConnectionString("LeaveDb"));

                return new LeaveDbContext(optionsBuilder.Options);
            }
        }
}
