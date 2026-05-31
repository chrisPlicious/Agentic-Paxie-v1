using NPaxAIChatAssistant.Api.Enums;

namespace NPaxAIChatAssistant.Api.Dtos
{
    public sealed record AgentSystemPromptsDto(string SystemPrompt, AgentType Type);
}
