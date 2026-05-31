using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Mapper.Custom;
using NPaxAIChatAssistant.Api.Repositories.EmbeddingLogRepo;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;
using NPaxAIChatAssistant.Api.Repositories.QueryLogRepo;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class LoggingController : ControllerBase
    {
        private readonly IQueryLogRepository _qLogRepo;
        private readonly IEmbeddingLogRepository _eLogRepo;

        public LoggingController(IQueryLogRepository qRepository, IEmbeddingLogRepository eRepository)
        {
            _eLogRepo = eRepository;
            _qLogRepo = qRepository;
        }

        [HttpGet("GetQueryLogs")]
        public async Task<IActionResult> GetQueryLogs(int pageNumber, int pageSize)
        {
            try
            {
                IEnumerable<QueryLog> response = await _qLogRepo.GetPagedItems(pageNumber, pageSize);
                return Ok(response.ConvertToDto());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetEmbeddingLogs")]
        public async Task<IActionResult> GetEmbeddingLogs(int pageNumber, int pageSize, string productName = "")
        {
            try
            {
                return Ok(await _eLogRepo.GetPagedItemsWithProductFiltering(pageNumber, pageSize, productName));

            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("GetTotalQueryPages")]
        public async Task<IActionResult> GetTotalQueryPages(int pageSize = 10)
        {
            try
            {
                return Ok(await _qLogRepo.CountNumberOfPages(pageSize));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpGet("GetTotalEmbeddingPages")]
        public async Task<IActionResult> GetTotalEmbeddingPages(int pageSize = 10)
        {
            try
            {
                return Ok(await _eLogRepo.CountNumberOfPages(pageSize));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
