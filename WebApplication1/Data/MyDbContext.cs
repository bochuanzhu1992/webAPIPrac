using Microsoft.EntityFrameworkCore;
using WebApplication1.Models.Domain;

namespace WebApplication1.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> dbContextOptions) : base(dbContextOptions)
        {
               
        }

        public DbSet<Difficultys> Difficultys { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walk { get; set; }
        public DbSet<Image> Images { get;  set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //seed data for Difficultys
            var difficulties = new List<Difficultys>()
            {
                new Difficultys()
                {
                    Id = Guid.Parse("b1f5e8c0-1c2b-4d3a-9f5e-8c0b1c2b4d3a"),
                    Name = "Easy"
                },
                new Difficultys()
                {
                    Id = Guid.Parse("c2b4d3a9-f5e8-1c2b-4d3a-9f5e8c0b1c2b"),
                    Name = "Medium"
                },
                new Difficultys()
                {
                    Id = Guid.Parse("4d3a9f5e-8c0b-1c2b-4d3a-9f5e8c0b1c2b"),
                    Name = "Hard"
                }
            };
            modelBuilder.Entity<Difficultys>().HasData(difficulties);
            var regions = new List<Region>()
            {
                new Region()
                {
                    Id = Guid.Parse("a1b2c3d4-e5f6-7g8h-9i0j-k1l2m3n4o5p6"),
                    Name = "North",
                    Code = "N"
                },
                new Region()
                {
                    Id = Guid.Parse("b2c3d4e5-f6g7-8h9i-0j1k-l2m3n4o5p6q7"),
                    Name = "South",
                    Code = "S"
                },
                new Region()
                {
                    Id = Guid.Parse("c3d4e5f6-g7h8-9i0j-1k2l-m3n4o5p6q7r8"),
                    Name = "East",
                    Code = "E"
                },
                new Region()
                {
                    Id = Guid.Parse("d4e5f6g7-h8i9-0j1k-2l3m-n4o5p6q7r8s9"),
                    Name = "West",
                    Code = "W"
                }
            };
            modelBuilder.Entity<Region>().HasData(regions);

        }
    }
}
