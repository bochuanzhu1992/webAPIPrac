using Microsoft.AspNetCore.Identity;

namespace WebApplication1.Repositories
{
    public interface ITokenRepository
    {
        string CreateToken(IdentityUser user, string[] roles);
    }
}
