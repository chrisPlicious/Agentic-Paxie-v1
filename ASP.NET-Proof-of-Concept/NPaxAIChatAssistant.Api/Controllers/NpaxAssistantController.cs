using Microsoft.AspNetCore.Mvc;

namespace NPaxAIChatAssistant.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class NpaxAssistantController : ControllerBase
    {
        public NpaxAssistantController()
        {
        }

        [HttpGet("ChatBotQuery")]
        public async Task<IActionResult> ChatBotQuery([FromBody] string query)
        {
            return await Task.Run(() => Ok("This is a placeholder response from ChatBotQuery."));
        }
    }
}
