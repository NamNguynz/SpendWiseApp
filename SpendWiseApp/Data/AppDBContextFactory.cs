using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Text;

namespace SpendWiseApp.Data
{
    public sealed class AppDBContextFactory : IDesignTimeDbContextFactory<AppDBContext>
    {
        public AppDBContext CreateDbContext(string[] args)
        {
            var dbPath = Path.Combine(Path.GetTempPath(), "spendwise-design.db");
            var options = new DbContextOptionsBuilder<AppDBContext>().UseSqlite($"Data Source={dbPath}").Options;
            return new AppDBContext(options);
        }
    }
}
