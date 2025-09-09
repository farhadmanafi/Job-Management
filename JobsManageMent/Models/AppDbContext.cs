using Microsoft.EntityFrameworkCore;

namespace JobsManageMent.Models
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<JobEntity> Jobs { get; set; } = null!;
    }
}
