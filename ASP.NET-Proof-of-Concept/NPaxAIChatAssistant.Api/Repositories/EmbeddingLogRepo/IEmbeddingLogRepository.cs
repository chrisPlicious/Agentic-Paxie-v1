using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;
using static NPaxAIChatAssistant.Api.Dtos.CostingDtos;

namespace NPaxAIChatAssistant.Api.Repositories.EmbeddingLogRepo
{
    public interface IEmbeddingLogRepository : IGenericRepository<EmbeddingLogs>
    {
        Task<IEnumerable<EmbeddingLogs>> GetPagedItemsWithProductFiltering(int page, int pageSize, string productName);
    }
}
