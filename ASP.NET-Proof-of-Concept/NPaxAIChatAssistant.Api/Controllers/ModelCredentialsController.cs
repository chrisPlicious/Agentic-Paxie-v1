using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.Repositories.AccountProviderRepo;
using NPaxAIChatAssistant.Api.Services.AccountProvider;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class ModelCredentialsController: ControllerBase
    {
        private ILogger<ModelCredentialsController> _logger;
        private IAccountProviderService _accountService;

        public ModelCredentialsController(ILogger<ModelCredentialsController> logger, IAccountProviderService accountService)
        {
            _logger = logger;
            _accountService = accountService;
        }

        [HttpPost]
        public async Task<IActionResult> AddCrendentialForAI(AccountProviderDto data)
        {
            try
            {
                return Ok(await _accountService.AddAsync(data));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in AddCrendentialForAI");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAccountProviders()
        {
            try
            {
                return Ok(await _accountService.GetAllAsync());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{CredentialId}")]
        public async Task<IActionResult> GetModelCredential(int CredentialId)
        {
            try
            {
                return Ok(await _accountService.GetByIdAsync(CredentialId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCredential(AccountProviderUpdateDto data)
        {
            try
            {
                return Ok(await _accountService.UpdateAsync(data));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("UseModel")]
        public async Task<IActionResult> UseModelForAccount(AccountProviderUpdateImplementationDto data)
        {
            try
            {
                return Ok(await _accountService.UpdateServiceImplementation(data));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteModel(AccountProviderDeleteDto data)
        {
            try
            {
                return Ok(await _accountService.SoftDeleteAsync(data));
            }
            catch (Exception ex)
            {
                return BadRequest(new {Message = ex.Message, Status = false});
            }
        }
    }
}
