namespace NPaxAIChatAssistant.Api.Dtos
{
    public class CreateFeedbackDto{
        public int QueryLogId { get; set; }
        public bool IsPositive { get; set; }
        public string? Comment { get; set; }
    }

    public class UpdateFeedbackDto{
        public bool IsPositive { get; set; }
        public string? Comment { get; set; }
    }

    public sealed record FeedbackResponseDto(
        int Id,
        int QueryLogId,
        bool IsPositive,
        string? Comment,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        string? UserQuery,
        string? AIResponse,
        string? AnsweringModel
    );
}