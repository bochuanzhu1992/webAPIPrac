using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models.Domain;

namespace WebApplication1.Repositories
{
    public class SQLWalkRepository : IWalkRepository
    {
        public SQLWalkRepository(MyDbContext myDbContext)
        {
            myDbContext = myDbContext;
        }

        public MyDbContext myDbContext { get; }

        public async Task<Walk> CreateAsync(Walk walk)
        {
            await myDbContext.Walk.AddAsync(walk);
            await myDbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<Walk?> DeleteAsync(Guid id)
        {
            var existingWalk =await myDbContext.Walk.FirstOrDefaultAsync(e => e.Id == id);
            if (existingWalk == null)
            {
                return null;
            }
            myDbContext.Walk.Remove(existingWalk);
            await myDbContext.SaveChangesAsync();
            return existingWalk;
        }

        public async Task<List<Walk>> GetAll()
        {
          return await myDbContext.Walk.Include("Difficultys").Include("Region").ToListAsync();
        }

        public async Task<Walk?> GetByIdAsync(Guid id)
        {
          return await myDbContext.Walk.Include("Difficultys").
                Include("Region").
                FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Walk?> UpdateAsync(Guid id, Walk walk)
        {
            var existingWalk = await myDbContext.Walk.FirstOrDefaultAsync(e => e.Id == id);
            if(existingWalk == null)
            {
                return null;
            }
            existingWalk.Name = walk.Name;
            existingWalk.Description = walk.Description;
            existingWalk.LengthInKm = walk.LengthInKm;
            existingWalk.WalkImageUrl = walk.WalkImageUrl;
            existingWalk.DifficultyId = walk.DifficultyId;
            existingWalk.RegionId = walk.RegionId;
            await myDbContext.SaveChangesAsync();
            return existingWalk;
        }
    }
}
