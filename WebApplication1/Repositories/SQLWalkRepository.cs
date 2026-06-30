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

        public async Task<List<Walk>> GetAll()
        {
          return await myDbContext.Walk.ToListAsync();
        }
    }
}
