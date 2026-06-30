using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models.Domain;

namespace WebApplication1.Repositories
{
    public class SQLRegionRepository : IRegionRepository
    {
        private readonly MyDbContext dbContext;
        public SQLRegionRepository(MyDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<Region> CreateAsync(Region resgion)
        {
            await dbContext.Regions.AddAsync(resgion);
            await dbContext.SaveChangesAsync();
            return resgion;
        }

        public async Task<Region?> Delete(Guid id)
        {
            var existingRegion = await dbContext.Regions.FirstOrDefaultAsync(e => e.Id == id);
            if(existingRegion ==null)
            {
                return null;
            }
            dbContext.Regions.Remove(existingRegion);
            await dbContext.SaveChangesAsync();
            return existingRegion;
        }

        public async Task<List<Region>> GetAllAsync()
        {
          return await dbContext.Regions.ToListAsync();
        }

        public async Task<Region?> GetByIdAsync(Guid id)
        {
           return await dbContext.Regions.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Region?> Update(Guid id, Region region)
        {
            var exitingRegion = await dbContext.Regions.FirstOrDefaultAsync(e => e.Id == id);
            if(exitingRegion ==null)
            {
                return null;
            }
            exitingRegion.Code = region.Code;
            exitingRegion.Name = region.Name;
            exitingRegion.RegionImageUrl = region.RegionImageUrl;
            await dbContext.SaveChangesAsync();
            return exitingRegion;
        }
    }
}
