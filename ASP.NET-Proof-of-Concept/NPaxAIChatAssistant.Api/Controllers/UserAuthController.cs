using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.TokensGenerator;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserAuthController : ControllerBase
    {
        private readonly UserManager<User> _manager;
        private readonly ITokenGenerator _tokenGen;

        public UserAuthController(UserManager<User> manager, ITokenGenerator gen)
        {
            _manager = manager;
            _tokenGen = gen;
        }

        [HttpGet("GetUsers")]
        public IActionResult GetUsers()
        {
            var users = _manager.Users
                .Select(u => new
                {
                    u.Id,
                    u.UserName,
                    u.Email,
                    u.FirstName,
                    u.LastName,
                    u.CreateAt,
                    u.PasswordHash
                })
                .ToList();

            return Ok(users);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            User? user = await _manager.FindByIdAsync(id.ToString());
            if (user == null)
                return NotFound("User not found.");

            IdentityResult result = await _manager.DeleteAsync(user);
            if (result.Succeeded)
                return Ok("User deleted successfully.");

            return BadRequest(result.Errors);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            User user = new User
            {
                UserName = registerDto.UserName,
                Email = registerDto.Email,
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                CreateAt = registerDto.CreateAt
            };

            IdentityResult result = await _manager.CreateAsync(user, registerDto.Password);

            if (result.Succeeded)
                return Ok("User registered successfully.");

            return BadRequest(result.Errors);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(UserLoginDto loginDto)
        {
            User? user = await _manager.FindByNameAsync(loginDto.UserName);
            if (user == null)
                return Unauthorized("Invalid username or password.");

            bool passwordValid = await _manager.CheckPasswordAsync(user, loginDto.Password);
            if (!passwordValid)
                return Unauthorized("Invalid username or password.");

            string? token = _tokenGen.GenerateToken(user);
            if (token is null)
                return StatusCode(500, "Token generation failed.");

            Response.Cookies.Append("jwt-auth", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddDays(1)
            });

            return Ok(new { message = "Successfully authenticated", userId = user.Id.ToString() });
        }

        [HttpPost("Logout")]
        public IActionResult Logout()
        {
            if (!Request.Cookies.TryGetValue("jwt-auth", out string? token) || string.IsNullOrWhiteSpace(token))
                return BadRequest(new { IsLogout = false });

            Response.Cookies.Delete("jwt-auth", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
            });

            return Ok(new { IsLogout = true });
        }
    }
}
