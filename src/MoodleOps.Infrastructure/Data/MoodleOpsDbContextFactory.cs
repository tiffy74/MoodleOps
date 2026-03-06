using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoodleOps.Infrastructure.Data
{
    public class MoodleOpsDbContextFactory : IDesignTimeDbContextFactory<MoodleOpsDbContext>
    {
        public MoodleOpsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MoodleOpsDbContext>();
            optionsBuilder.UseSqlServer("Server=L033956;Database=MoodleOps;Trusted_Connection=True;TrustServerCertificate=True");

            return new MoodleOpsDbContext(optionsBuilder.Options);
        }
    }
}
