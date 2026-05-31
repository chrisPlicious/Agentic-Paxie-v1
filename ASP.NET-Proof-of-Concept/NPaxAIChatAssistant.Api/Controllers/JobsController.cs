using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.Dtos;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class JobsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public JobsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("AddJobOpenings")]
        public async Task<IActionResult> AddJobOpenings(JobOpeningsRequest request)
        {
            try
            {
                await _context.AddAsync(new EFModels.NpaxJobs
                {
                    JobTitle = request.JobTitle,
                    JobDescription = request.JobDescription,
                    JobRequirements = request.JobRequirements,
                    IsActive = true
                });
                await _context.SaveChangesAsync();
                return Ok("Job opening added successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetJobOpenings")] 
        public async Task<IActionResult> GetJobOpenings()
        {
            try
            {
                var jobs = await _context.JobOpenings.AsNoTracking().ToListAsync();
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("UpdateJobOpeningStatus/{jobId}")]
        public async Task<IActionResult> UpdateJobOpeningStatus(int jobId, bool isActive)
        {
            try
            {
                var job = await _context.JobOpenings.FindAsync(jobId);
                if ( job is null ) throw new Exception("Job opening not found.");
                job.IsActive = isActive;
                await _context.SaveChangesAsync();
                return Ok("Job opening status updated successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
