using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.Mapper.Custom;
using NPaxAIChatAssistant.Api.Repositories.AccountProviderRepo;
using NPaxAIChatAssistant.Api.Repositories.ProviderRepo;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ProviderController : ControllerBase
    {
        private readonly ILogger<ProviderController> _logger;
        private readonly IProviderRepository _repo;
        private readonly IAccountProviderRepository _accountRepo;
        public ProviderController(ILogger<ProviderController> logger, IProviderRepository repo, IAccountProviderRepository accountRepo)
        {
            _repo = repo;
            _logger = logger;
            _accountRepo = accountRepo;
        }

        [HttpPost]
        public async Task<IActionResult> AddProvider(ProviderDto data)
        {
            try
            {
                EFModels.ServiceProvider response = await _repo.AddAsync(new EFModels.ServiceProvider
                {
                    Name = data.Name,
                    IsActive = data.isActive
                });
                return Ok(response.ConvertToDto());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding provider");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProviders()
        {
            try
            {
                return Ok((await _repo.GetAllAsync()).ConvertToDto());
            }
            catch (Exception ex )
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{ProviderId}")]
        public async Task<IActionResult> GetProvider(int ProviderId)
        {
            try
            {
                return Ok((await _repo.GetByIdAsync(ProviderId))?.ConvertToDto() ?? throw new Exception("Provider not found"));
            }
            catch (Exception ex )
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("ProviderModels")]
        public async Task<IActionResult> GetProviderModels(string Provider)
        {
            try
            {
                
                EFModels.ServiceProvider? responseProvider =  await _repo.GetProviderByNameWithAccounts(Provider);
                if (responseProvider is null || responseProvider.AccountProviders is null)
                {
                    return NotFound("Provider not found");
                }
                return Ok(responseProvider.AccountProviders.Select(prop => new { prop.ModelName }).Distinct());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProvider(ProviderUpdateDto data)
        {
            try
            {
                EFModels.ServiceProvider response = await _repo.UpdateAsync(new EFModels.ServiceProvider
                {
                    Id = data.Id,
                    Name = data.Name,
                    IsActive = data.isActive
                });
                return Ok(response.ConvertToDto());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
