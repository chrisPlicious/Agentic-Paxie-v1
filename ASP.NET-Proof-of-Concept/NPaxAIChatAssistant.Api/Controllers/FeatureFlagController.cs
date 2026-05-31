using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.Services.FeatureFlag;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class FeatureFlagsController : ControllerBase
    {
        private readonly IFeatureFlagService _service;

        public FeatureFlagsController(IFeatureFlagService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{name}")]
        public async Task<IActionResult> Get(string name)
            => Ok(new { isEnabled = await _service.IsEnabledAsync(name) });

        /// <summary>
        /// Public endpoint — no auth required. Used by the login page to check
        /// flags before the user has authenticated (e.g. AutoGuestLogin).
        /// </summary>
        [AllowAnonymous]
        [HttpGet("public/{name}")]
        public async Task<IActionResult> GetPublic(string name)
            => Ok(new { isEnabled = await _service.IsEnabledAsync(name) });

        [HttpPost]
        public async Task<IActionResult> Create(CreateFeatureFlagDto dto)
        {
            await _service.CreateAsync(dto.Name, dto.IsEnabled, "admin");
            return Ok();
        }

        [HttpPut("{name}")]
        public async Task<IActionResult> Toggle(string name, ToggleFeatureFlagDto dto)
        {
            try
            {
                await _service.ToggleAsync(name, dto.IsEnabled, "admin");
            }
            catch (Exception ex) when (ex.Message == "Feature flag not found.")
            {
                await _service.CreateAsync(name, dto.IsEnabled, "admin");
            }
            return Ok();
        }

        [HttpDelete("{name}")]
        public async Task<IActionResult> Delete(string name)
        {
            await _service.DeleteAsync(name);
            return Ok();
        }
    }
}
