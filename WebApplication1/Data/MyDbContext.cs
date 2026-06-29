using Microsoft.EntityFrameworkCore;
using WebApplication1.Models.Domain;

namespace WebApplication1.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
               
        }

        public DbSet<Difficultys> Difficultys { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walk { get; set; }
    }
}
