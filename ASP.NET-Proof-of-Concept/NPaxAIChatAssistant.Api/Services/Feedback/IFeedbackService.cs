using NPaxAIChatAssistant.Api.Dtos;

namespace NPaxAIChatAssistant.Api.Services.Feedback
{
    public interface IFeedbackService
    {
        Task<FeedbackResponseDto> CreateAsync(CreateFeedbackDto dto);
        Task<FeedbackResponseDto?> GetByIdAsync(int id);
        Task<FeedbackResponseDto?> GetByQueryLogIdAsync(int queryLogId);
        Task<IEnumerable<FeedbackResponseDto>> GetPagedAsync(int pageNumber, int pageSize, bool? isPositive = null);
        Task<double> GetTotalPagesAsync(int pageSize, bool? isPositive = null);
        Task<FeedbackResponseDto> UpdateAsync(int id, UpdateFeedbackDto dto);
        Task<byte[]> ExportCsvAsync(DateTime startDate, DateTime endDate, bool? isPositive = null);
    }
}