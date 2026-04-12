using Microsoft.EntityFrameworkCore;
namespace DbOperationsWithEfCoreApp

{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
