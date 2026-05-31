using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.FeedbackRepo
{
    public interface IFeedbackRepository : IGenericRepository<Feedback>
    {
        Task<Feedback?> GetByQueryLogIdAsync(int queryLogId);
        Task<IEnumerable<Feedback>> GetPagedWithQueryLog(int pageNumber, int pageSize, bool? isPositive = null);
        Task<IEnumerable<Feedback>> GetByDateRangeWithQueryLog(DateTime startDate, DateTime endDate, bool? isPositive = null);
        Task<double> CountFilteredPages(int pageSize, bool? isPositive = null);
    }
}