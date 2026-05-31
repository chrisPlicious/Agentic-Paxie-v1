namespace NPaxAIChatAssistant.Api.EFModels
{
    public class Feedback
    {
        public int Id { get; set; }
        public int QueryLogId { get; set; }
        public bool IsPositive { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public QueryLog? QueryLog { get; set; }
    }
}