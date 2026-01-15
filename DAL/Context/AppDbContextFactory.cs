using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.IdentityModel.Protocols;
using System.Configuration;

namespace DAL.Context
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // ĐỌC connection string từ App.config
            var connStr = ConfigurationManager
                .ConnectionStrings["DefaultConnection"]
                ?.ConnectionString;

            if (string.IsNullOrWhiteSpace(connStr))
                throw new ConfigurationErrorsException(
                    "Không tìm thấy DefaultConnection trong App.config");

            optionsBuilder.UseSqlServer(connStr);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
