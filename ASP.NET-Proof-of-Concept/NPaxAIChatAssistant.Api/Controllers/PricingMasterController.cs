using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Mapper.Custom;
using NPaxAIChatAssistant.Api.Repositories.ProviderModelPricingRepo;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class PricingMasterController : ControllerBase
    {
        private readonly IProviderModelPricingRepository _repository;

        public PricingMasterController(IProviderModelPricingRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPricing()
        {
            try
            {
                IEnumerable<ProviderModelPricingMaster> entities = await _repository.GetAllAsync();
                if (!entities.Any())
                {
                    return NotFound("No pricing masters found");
                }
                return Ok(entities.ConvertToDto());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetPricingMasterById(int Id)
        {
            try
            {
                ProviderModelPricingMaster? entity = await _repository.GetByIdAsync(Id);
                if (entity is null)
                {
                    return NotFound("Pricing master not found");
                }
                return Ok(entity.ConvertToDto());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddPricing(ProviderModelPricingRequest data)
        {
            try
            {
                await _repository.AddAsync(new EFModels.ProviderModelPricingMaster
                {
                    ModelName = data.ModelName,
                    InputPricePerMillionToken = data.InputPricePerMillionToken,
                    CachedInputPricePerMillionToken = data.CachedinputPricePerMillionToken,
                    OutputPricePerMillionToken = data.OutputPricePerMillionToken,
                    ServiceProviderId = data.ServiceProviderId
                });
                return Ok(new { Message = "Pricing added successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> EditPricing(ProviderModelPricingEditRequest data)
        {
            try
            {
                ProviderModelPricingMaster? entity = await _repository.GetByIdAsync(data.Id);
                if (entity is null)
                {
                    return NotFound("Pricing master not found");
                }
                entity.InputPricePerMillionToken = data.InputPricePerMillionToken;
                entity.OutputPricePerMillionToken = data.OutputPricePerMillionToken;
                entity.CachedInputPricePerMillionToken = data.CachedinputPricePerMillionToken;
                await _repository.ContextSaveChangesAsync();
                return Ok(new { Message = "Pricing updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("SoftDelete")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            try
            {
                bool result = await _repository.SoftDeleteAsync(id);
                if (result)
                {
                    return Ok(new { Message = "Pricing deleted successfully" });
                }
                return NotFound("Pricing master not found");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}