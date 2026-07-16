using Microsoft.EntityFrameworkCore.Design;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arenio.Persistence.Contexts
{
    public class ArenioDbContextFactory : IDesignTimeDbContextFactory<ArenioDbContext>
    {
        public ArenioDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ArenioDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=LAPTOP-SO94SQBE;Database=ArenioDb2;Trusted_Connection=True;TrustServerCertificate=True;");

            return new ArenioDbContext(optionsBuilder.Options);
        }
    }
}
