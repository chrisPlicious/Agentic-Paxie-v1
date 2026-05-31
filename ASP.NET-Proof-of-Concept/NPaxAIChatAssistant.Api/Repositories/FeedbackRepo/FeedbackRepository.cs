using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.FeedbackRepo
{
    public class FeedbackRepository : GenericRepository<Feedback>, IFeedbackRepository
    {
        public FeedbackRepository(AppDbContext context) : base(context) { }

        public async Task<Feedback?> GetByQueryLogIdAsync(int queryLogId)
        {
            return await _context.Feedbacks
                .Include(f => f.QueryLog)
                .FirstOrDefaultAsync(f => f.QueryLogId == queryLogId);
        }

        public async Task<IEnumerable<Feedback>> GetPagedWithQueryLog(
            int pageNumber, int pageSize, bool? isPositive = null)
        {
            var query = _context.Feedbacks
                .Include(f => f.QueryLog)
                .AsQueryable();

            if (isPositive.HasValue)
                query = query.Where(f => f.IsPositive == isPositive.Value);

            return await query
                .OrderByDescending(f => f.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<double> CountFilteredPages(int pageSize, bool? isPositive = null)
        {
            var query = _context.Feedbacks.AsQueryable();
            if (isPositive.HasValue)
                query = query.Where(f => f.IsPositive == isPositive.Value);

            double total = Convert.ToDouble(await query.CountAsync());
            return Math.Ceiling(total / pageSize);
        }

        public async Task<IEnumerable<Feedback>> GetByDateRangeWithQueryLog( DateTime startDate, DateTime endDate, bool? isPositive = null)
        {
            var query =  _context.Feedbacks
                .Include(f => f.QueryLog)
                .Where(f => f.CreatedAt >= startDate && f.CreatedAt <= endDate);

            if (isPositive.HasValue)
                query = query.Where(f => f.IsPositive == isPositive.Value);

            return await query.OrderByDescending(f => f.CreatedAt).ToListAsync();
        }
    }
}
