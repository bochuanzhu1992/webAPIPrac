using WebApplication1.Models.Domain;

namespace WebApplication1.Repositories
{
    public interface IRegionRepository
    {
        Task<List<Region>> GetAllAsync();
        Task<Region?> GetByIdAsync(Guid id);
        Task<Region> CreateAsync(Region resgion);
        Task<Region?> Update(Guid id, Region region);
        Task<Region?> Delete(Guid id);
    }
}
