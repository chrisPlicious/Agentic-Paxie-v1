using NPaxAIChatAssistant.Api.Enums;
using System.Drawing;

namespace NPaxAIChatAssistant.Api.EFModels
{
    public class AgentSystemPrompt
    {
        public int Id { get; set; }
        public string SystemPrompt { get; set; } = string.Empty;
        public AgentType AgentType { get; set; }
    }
}
