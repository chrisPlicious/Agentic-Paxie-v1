namespace NPaxAIChatAssistant.Api.EFModels
{
    public class DocumentTags
    {
        public int Id { get; set; }
        public string TagName { get; set; } = string.Empty;
        public bool IsProductTag { get; set; }
    }
}
