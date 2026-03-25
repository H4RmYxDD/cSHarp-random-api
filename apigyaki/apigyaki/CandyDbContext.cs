using Microsoft.EntityFrameworkCore;

namespace apigyaki
{
    public class CandyDbContext(DbContextOptions<CandyDbContext> options): DbContext(options)
    {
        public DbSet<Product> Products { get; set; }
    }
}
