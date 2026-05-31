using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Repositories.EncryptionRepo;
using NPaxAIChatAssistant.Api.Services.Encryption;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class SecurityController : ControllerBase
    {

        private IEncryptionRepository _encryptionRepo;
        public SecurityController(IEncryptionRepository repository)
        {
            _encryptionRepo = repository;
        }


        [HttpGet]
        public async Task<IActionResult> GetPublicKey()
        {
            try
            {
                return Ok(await _encryptionRepo.GetPublicKey());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
