using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AgentSystemPromptsController : ControllerBase
    {
        private readonly IGenericRepository<AgentSystemPrompt> _agentRepository;
        public AgentSystemPromptsController([FromKeyedServices(nameof(AgentSystemPrompt))] IGenericRepository<AgentSystemPrompt> repository)
        {
            _agentRepository = repository;
        }


        [HttpPost]
        public async Task<IActionResult> UpdateAgentSytemPrompt(AgentSystemPrompt data)
        {
            try
            {
                AgentSystemPrompt? agent = await _agentRepository.GetByIdAsync(data.Id);
                if (agent == null)
                {
                    return NotFound("Agent not found");
                }
                agent.SystemPrompt = data.SystemPrompt;
                await _agentRepository.ContextSaveChangesAsync();
                return Ok(agent);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                return Ok(await _agentRepository.GetAllAsync());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
