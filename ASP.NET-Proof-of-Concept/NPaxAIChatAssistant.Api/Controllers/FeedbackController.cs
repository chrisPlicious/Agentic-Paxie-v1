using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.Services.Feedback;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _service;

        public FeedbackController(IFeedbackService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateFeedbackDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10, bool? isPositive = null)
        {
            try
            {
                var items = await _service.GetPagedAsync(pageNumber, pageSize, isPositive);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("pages")]
        public async Task<IActionResult> GetTotalPages(int pageSize = 10, bool? isPositive = null)
        {
            try
            {
                return Ok(await _service.GetTotalPagesAsync(pageSize, isPositive));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportCsv(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] bool? isPositive = null
        )
        {
            var utcStart = DateTime.SpecifyKind(startDate, DateTimeKind.Utc);
            var utcEnd = DateTime.SpecifyKind(endDate.AddDays(1).AddTicks(-1), DateTimeKind.Utc);
            var csvBytes = await _service.ExportCsvAsync(utcStart, utcEnd, isPositive);
            return File(csvBytes, "text/csv", $"feedbacks_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.csv");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateFeedbackDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(id, dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}