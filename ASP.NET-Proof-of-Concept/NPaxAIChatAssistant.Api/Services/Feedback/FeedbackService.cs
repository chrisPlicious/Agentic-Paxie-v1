using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.Mapper.Custom;
using NPaxAIChatAssistant.Api.Repositories.FeedbackRepo;
using System.Text;

namespace NPaxAIChatAssistant.Api.Services.Feedback
{
    public class FeedbackService : IFeedbackService
    {
        private readonly IFeedbackRepository _repo;

        public FeedbackService(IFeedbackRepository repo)
        {
            _repo = repo;
        }

        public async Task<FeedbackResponseDto> CreateAsync(CreateFeedbackDto dto)
        {
            var existing = await _repo.GetByQueryLogIdAsync(dto.QueryLogId);
            if (existing != null)
                throw new Exception("Feedback already exists for this query log.");

            var feedback = new EFModels.Feedback
            {
                QueryLogId = dto.QueryLogId,
                IsPositive = dto.IsPositive,
                Comment = dto.Comment,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _repo.AddAsync(feedback);
            var result = await _repo.GetByQueryLogIdAsync(created.QueryLogId);
            return result!.ConvertToDto();
        }

        public async Task<FeedbackResponseDto?> GetByIdAsync(int id)
        {
            var feedback = await _repo.GetByIdAsync(id);
            return feedback?.ConvertToDto();
        }

        public async Task<FeedbackResponseDto?> GetByQueryLogIdAsync(int queryLogId)
        {
            var feedback = await _repo.GetByQueryLogIdAsync(queryLogId);
            return feedback?.ConvertToDto();
        }

        public async Task<IEnumerable<FeedbackResponseDto>> GetPagedAsync(
            int pageNumber, int pageSize, bool? isPositive = null)
        {
            var items = await _repo.GetPagedWithQueryLog(pageNumber, pageSize, isPositive);
            return items.ConvertToDto();
        }

        public async Task<double> GetTotalPagesAsync(int pageSize, bool? isPositive = null)
        {
            return await _repo.CountFilteredPages(pageSize, isPositive);
        }

        public async Task<FeedbackResponseDto> UpdateAsync(int id, UpdateFeedbackDto dto)
        {
            var feedback = await _repo.GetByIdAsync(id)
                ?? throw new Exception("Feedback not found.");

            feedback.IsPositive = dto.IsPositive;
            feedback.Comment = dto.Comment;
            feedback.UpdatedAt = DateTime.UtcNow;

            await _repo.UpdateAsync(feedback);
            var result = await _repo.GetByQueryLogIdAsync(feedback.QueryLogId);
            return result!.ConvertToDto();
        }

        public async Task<byte[]> ExportCsvAsync(DateTime startDate, DateTime endDate, bool? isPositive = null)
        {
            var feedbacks = await _repo.GetByDateRangeWithQueryLog(startDate, endDate, isPositive);
            var sb = new StringBuilder();
            sb.AppendLine("Date,User Query,AI Response,Sentiment,Comment");

            foreach (var f in feedbacks)
            {
                var localTime = TimeZoneInfo.ConvertTimeFromUtc(
                    DateTime.SpecifyKind(f.CreatedAt, DateTimeKind.Utc),
                    TimeZoneInfo.FindSystemTimeZoneById("Asia/Manila"));
                var date = EscapeCsvField(localTime.ToString("M/d/yyyy h:mm:ss tt"));
                var userQuery = EscapeCsvField(f.QueryLog?.UserQuery ?? "");
                var aiResponse = EscapeCsvField(StripMarkdownLinks(f.QueryLog?.AIResponse ?? ""));
                var sentiment = f.IsPositive ? "Positive" : "Negative";
                var comment = EscapeCsvField(f.Comment ?? "");
                sb.AppendLine($"{date},{userQuery},{aiResponse},{sentiment},{comment}");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        private static string EscapeCsvField(string field)
        {
            if (field.Contains('"') || field.Contains(',') || field.Contains('\n') || field.Contains('\r'))
                return $"\"{field.Replace("\"", "\"\"")}\"";
            return field;
        }

        private static string StripMarkdownLinks(string text)
        {
            // Converts [link text](url) → link text
            return System.Text.RegularExpressions.Regex.Replace(text, @"\[([^\]]+)\]\([^\)]+\)", "$1");
        }

    }
}