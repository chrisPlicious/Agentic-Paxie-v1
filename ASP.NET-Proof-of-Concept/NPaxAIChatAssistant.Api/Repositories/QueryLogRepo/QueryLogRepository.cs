using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;
using static NPaxAIChatAssistant.Api.Dtos.CostingDtos;

namespace NPaxAIChatAssistant.Api.Repositories.QueryLogRepo
{
    public class QueryLogRepository : GenericRepository<QueryLog>, IQueryLogRepository
    {
        public QueryLogRepository(AppDbContext db) : base(db)
        {
        }
        public override async Task<IEnumerable<QueryLog>> GetPagedItems(int pageNumber, int pageSize = 10) =>
             await _context.QueryLogs
                .OrderByDescending(prop => prop.TimeStamp)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            

    }
}
