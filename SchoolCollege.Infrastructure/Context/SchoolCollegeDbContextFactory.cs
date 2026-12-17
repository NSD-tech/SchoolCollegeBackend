using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SchoolCollege.Infrastructure.Context
{
    public class SchoolCollegeDbContextFactory
        : IDesignTimeDbContextFactory<SchoolCollegeDbContext>
    {
        public SchoolCollegeDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<SchoolCollegeDbContext>();

            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-VTN7J5I\\SQLEXPRESS;Database=SchoolCollegeDb;Trusted_Connection=True;TrustServerCertificate=True;");

            return new SchoolCollegeDbContext(optionsBuilder.Options);
        }
    }
}