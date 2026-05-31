using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Services.Costing;
using static NPaxAIChatAssistant.Api.Dtos.CostingDtos;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class CostingController : ControllerBase
    {
        private readonly ICostingService _costingService;
        public CostingController(ICostingService costingService)
        {
            _costingService = costingService;
        }

        // query cost endpoints
        // get all query costs
        [HttpGet("query")]
        public async Task<ActionResult<IEnumerable<QueryCostDto>>> GetAllQueryCosts()
        {
            var result = await _costingService.CalculateAllQueriesTotalCostAsync();
            return Ok(result);
        }

        // return one query log
        [HttpGet("query/{id}")]
        public async Task<ActionResult<QueryCostDto>> GetQueryCost(int id)
        {
            try
            {
                var result = await _costingService.CalculateQueryCostByIdAsync(id);
                return Ok(result);
            } 
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // embedding costs endpoints
        // returns all embedding costs
        [HttpGet("embedding")]
        public async Task<ActionResult<IEnumerable<EmbeddingCostDto>>> GetAllEmbeddings()
        {
            var result = await _costingService.CalculateAllEmbeddingTotalCostAsync();
            return Ok(result);
        }

        // returns cost of one embedding log
        [HttpGet("embedding/{id}")]
        public async Task<ActionResult<EmbeddingCostDto>> GetEmbeddingCost(int id)
        {
            var logs = await _costingService.CalculateAllEmbeddingTotalCostAsync();

            var result = logs.FirstOrDefault(x => x.EmbeddingLogId == id);

            if (result == null)
                return NotFound(new { message = "Embedding log not found" });

            return Ok(result);
        }

        // endpoint for displaying dashboard data
        [HttpGet("Dashboard")]
        public async Task<ActionResult<CostDashBoardDto>> GetDashBoard()
        {
            var result = await _costingService.GetCostDashBoardAsync();
            return Ok(result);
        }

        [HttpGet("by-user")]
        public async Task<ActionResult<IEnumerable<UserCostSummaryDto>>> GetCostsByUser()
        {
            var result = await _costingService.GetCostsByUserAsync();
            return Ok(result);
        }
    }
}
