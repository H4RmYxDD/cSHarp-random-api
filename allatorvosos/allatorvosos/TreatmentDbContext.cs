using Microsoft.EntityFrameworkCore;

namespace allatorvosos
{
    public class TreatmentDbContext(DbContextOptions<TreatmentDbContext>options):DbContext(options)
    {
        public DbSet<Treatment> Treatments { get; set; }
    }
}
