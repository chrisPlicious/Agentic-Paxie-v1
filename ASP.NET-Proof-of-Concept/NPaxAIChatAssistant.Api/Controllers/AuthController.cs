using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.TokensGenerator;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<Admin> _manager;
        private readonly ITokenGenerator _tokenGen;
        public AuthController(UserManager<Admin> manager, ITokenGenerator gen)
        {
            _manager = manager;
            _tokenGen = gen;
        }


        /// <summary>
        /// This controller is used for creating admin user, you must send username, email, password, first name, last name and create at in the body
        /// </summary>
        /// <param name="registerDto"></param>
        /// <returns></returns>
        [HttpPost("CreateAdmin")]
        public async Task<IActionResult> CreateAdmin(RegisterDto registerDto)
        {
            Admin admin = new Admin
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                CreateAt = registerDto.CreateAt
            };

            IdentityResult? result = await _manager.CreateAsync(admin, registerDto.Password);

            if (result.Succeeded)
            {
                return Ok("Admin user created successfully.");
            }
            else
            {
                return BadRequest(result.Errors);
            }
        }

        /// <summary>
        /// This controller is used for login and generating jwt token cookie, you must send username and password in the body
        /// </summary>
        /// <param name="loginDto"></param>
        /// <returns></returns>
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            Admin? admin = await _manager.FindByNameAsync(loginDto.UserName);
            if (admin == null)
                return Unauthorized("Invalid username or password.");

            bool passwordValid = await _manager.CheckPasswordAsync(admin, loginDto.Password);
            if (!passwordValid)
                return Unauthorized("Invalid username or password.");

            string? token = _tokenGen.GenerateToken(admin);
            if (token is null)
            {
                return StatusCode(500, "Token generation failed.");
            }
            else
            {
                Response.Cookies.Append("jwt-auth", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddDays(1)
                });
            }
            return Ok("Successfully authenticated");
        }


        /// <summary>
        /// this controller is used for logout and deleting the existing jwt token cookie
        /// </summary>
        /// <returns></returns>
        [HttpPost("Logout")]
        public IActionResult Logout()
        {
            if ( !Request.Cookies.TryGetValue("jwt-auth", out string? token) || string.IsNullOrWhiteSpace(token))
            {
                return BadRequest(new { IsLogout = false });
            }
            Response.Cookies.Delete("jwt-auth", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
            });
            return Ok(new { IsLogout = true } );
        }
    }
}