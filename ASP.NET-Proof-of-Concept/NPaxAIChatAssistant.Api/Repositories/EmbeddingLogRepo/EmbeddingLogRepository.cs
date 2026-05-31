using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;
using static NPaxAIChatAssistant.Api.Dtos.CostingDtos;

namespace NPaxAIChatAssistant.Api.Repositories.EmbeddingLogRepo
{
    public class EmbeddingLogRepository: GenericRepository<EmbeddingLogs>, IEmbeddingLogRepository
    {
        public EmbeddingLogRepository(AppDbContext context) : base(context)
        {
        }


        public async Task<IEnumerable<EmbeddingLogs>> GetPagedItemsWithProductFiltering(int page, int pageSize, string productName)
        {
            return await _context.EmbeddingLogs.AsNoTracking()
                            .Where(property => property.ProductName.ToLower().Contains(productName.ToLower()))
                            .OrderByDescending(property => property.TimeStamp)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToListAsync();
        }


    }
}
