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

        public async Task<List<Walk>> GetAll(string? filterOn = null, string? filterQuery = null,
            string? sortBy = null, bool isAscending = true, int pageNumber = 1, int pageSize = 1000)
        {
          var walks = myDbContext.Walk.Include("Difficultys").Include("Region").AsQueryable();
            //filtering
            if (string.IsNullOrWhiteSpace(filterOn) == false && string.IsNullOrWhiteSpace(filterQuery) == false)
            {
                if (filterOn.Equals("Name", StringComparison.OrdinalIgnoreCase))
                {
                    walks = walks.Where(x => x.Name.Contains(filterQuery));
                }
            }
            //sorting
            if(string.IsNullOrWhiteSpace(sortBy)==false)
            {
                if(sortBy.Equals("Name",StringComparison.OrdinalIgnoreCase))
                {
                    walks=isAscending ? walks.OrderBy(x => x.Name):walks.OrderByDescending(x => x.Name);
                }
                else if(sortBy.Equals("Length",StringComparison.OrdinalIgnoreCase))
                {
                    walks = isAscending ? walks.OrderBy(x => x.LengthInKm) : walks.OrderByDescending(x => x.LengthInKm);
                }
            }
            //pagination
            var skipResults = (pageNumber - 1) * pageSize;
            return await walks.Skip(skipResults).Take(pageSize).ToListAsync();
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
