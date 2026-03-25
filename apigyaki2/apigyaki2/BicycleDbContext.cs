using Microsoft.EntityFrameworkCore;

namespace apigyaki2
{
    public class BicycleDbContext(DbContextOptions<BicycleDbContext>options):DbContext(options)
    {
        public DbSet<Bicycle> Szemelyek { get; set; }
    }
}
