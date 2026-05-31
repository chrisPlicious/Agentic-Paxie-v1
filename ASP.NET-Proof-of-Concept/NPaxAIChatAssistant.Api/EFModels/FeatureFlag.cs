namespace NPaxAIChatAssistant.Api.EFModels
{
    public class FeatureFlag
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public bool IsEnabled { get; set; }
        public DateTime UpdatedAt {  get; set; }
        public string? UpdatedBy { get; set; }
    }
}
