using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CustomerManage.Database.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<AppDbContext>();

            var conn = Environment.GetEnvironmentVariable("CUSTOMERMANAGER_CONNECTION")
                       ?? "Server=localhost\\SQLEXPRESS;Database=CustomerManager;Trusted_Connection=True;MultipleActiveResultSets=true;";

            builder.UseSqlServer(conn);

            return new AppDbContext(builder.Options);
        }
    }
}
