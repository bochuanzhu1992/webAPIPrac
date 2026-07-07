using WebApplication1.Data;
using WebApplication1.Models.Domain;

namespace WebApplication1.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        public IWebHostEnvironment WebHostEnvironment { get; }
        public IHttpContextAccessor HttpContextAccessor { get; }
        public MyDbContext MyDbContext { get; }

        public LocalImageRepository(IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor,
            MyDbContext myDbContext)
        {
            WebHostEnvironment = webHostEnvironment;
            HttpContextAccessor = httpContextAccessor;
            MyDbContext = myDbContext;
        }

        public async Task<Image> Upload(Image image)
        {
            var localFilePath = Path.Combine(WebHostEnvironment.ContentRootPath, "Images", image.FileName, image.FileExtension);
            using var stream = new FileStream(localFilePath, FileMode.Create);
            await image.File.CopyToAsync(stream);

            var urlFilePath = $"{HttpContextAccessor.HttpContext.Request.Scheme}://{HttpContextAccessor.HttpContext.Request.Host}/Images/{image.FileName}{image.FileExtension}";
            image.FilePath = urlFilePath;
            await MyDbContext.Images.AddAsync(image);
            await MyDbContext.SaveChangesAsync();
            return image;
        }
    }
}
