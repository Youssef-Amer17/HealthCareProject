using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthCareProject.Data
{
    internal class HealthCareDbContextFactory : IDesignTimeDbContextFactory<HealthCareDbContext>
    {
        public HealthCareDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<HealthCareDbContext>();
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=HealthCareDb;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return new HealthCareDbContext(optionsBuilder.Options);
        }
    }
}
