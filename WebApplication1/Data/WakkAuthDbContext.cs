using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models.Domain;

namespace WebApplication1.Data
{
    public class WakkAuthDbContext : IdentityDbContext
    {
        public WakkAuthDbContext(DbContextOptions<WakkAuthDbContext> option) : base(option)
        {
            
        }
        public DbSet<Difficultys> Difficultys { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }
        public DbSet<Image> images { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            var readerRoleId = "b1f5e8c0-1c2b-4d3a-9f5e-8c0b1c2b4d3a";
            var writerRoleId = "c2b4d3a9-f5e8-1c2b-4d3a-9f5e8c0b1c2b";
            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = readerRoleId,
                    Name = "Reader",
                    NormalizedName = "READER"
                }
            };
            builder.Entity<IdentityRole>().HasData(roles);
        }
    }
}
