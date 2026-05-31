namespace NPaxAIChatAssistant.Api.Dtos
{
    public class CreateFeatureFlagDto
    {
        public string Name { get; set; } = default!;
        public bool IsEnabled { get; set; }
    }
}
