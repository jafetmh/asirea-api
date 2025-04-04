using Microsoft.EntityFrameworkCore;

namespace asirea_api.Models
{
    public class AsireaDbContext: DbContext
    {
        public AsireaDbContext(DbContextOptions<AsireaDbContext> options):base(options) {}

        public DbSet<User> Users { get; set; }
    }
}
