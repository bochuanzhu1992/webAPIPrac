using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models.DTO;
using WebApplication1.Repositories;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> UserManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager, ITokenRepository tokenRepository) 
        {
            UserManager = userManager;
            this.tokenRepository = tokenRepository;
        }


        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var identityUser = new IdentityUser
            {
                UserName = registerRequestDto.UserName,
                Email = registerRequestDto.UserName
            };

            var identityResult = await UserManager.CreateAsync(identityUser, registerRequestDto.Password);
            if(identityResult.Succeeded)
            {
                //add roles to user
                if (registerRequestDto.Roles !=null && registerRequestDto.Roles.Any()) 
                {
                    identityResult=  await UserManager.AddToRolesAsync(identityUser, registerRequestDto.Roles);
                    if(identityResult.Succeeded)
                    {
                        return Ok("User was registered. please login");
                    }
                }
            }
            return BadRequest("error");
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var user = await UserManager.FindByNameAsync(loginRequestDto.UserName);
            if(user!=null)
            {
               var checkPasswordResult = await UserManager.CheckPasswordAsync(user, loginRequestDto.Password);
                if(checkPasswordResult)
                {
                    //get roles for user
                    var roles = await UserManager.GetRolesAsync(user);
                    //create token and return it
                    if(roles !=null)
                    {
                     var jwtToken = tokenRepository.CreateToken(user, roles.ToArray());
                     var response = new LoginResponseDto
                     {
                         JwtToken = jwtToken,
                     };
                        return Ok(response);
                    }
                }
            }
            return BadRequest("error");
        }
    }
}
