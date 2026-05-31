using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.EFModels;
using static NPaxAIChatAssistant.Api.Dtos.CostingDtos;

namespace NPaxAIChatAssistant.Api.Services.Costing
{
    public interface ICostingService
    {
        // ----- QUERY LOG COST -----
        // Cost of answering model only
        Task<double> CalculateAnsweringCostAsync(QueryLog log);

        // Cost of reflection model only
        Task<double> CalculateReflectionCostAsync(QueryLog log);

        // Total cost of one query
        Task<QueryCostDto> CalculateQueryTotalCostAsync(QueryLog log);

        // total cost of one query by ID
        Task<QueryCostDto> CalculateQueryCostByIdAsync(int queryLogId);

        // total cost of all queries
        Task<IEnumerable<QueryCostDto>> CalculateAllQueriesTotalCostAsync();

        // ----- EMBEDDING LOG COST -----
        // cost of llm model
        Task<Double> CalculateLLMCostAsync(EmbeddingLogs log);
        // cost of embedding model provider
        Task<Double> CalculateEmbeddingProviderCostAsync(EmbeddingLogs log);
        // total cost of one embedding log
        Task<EmbeddingCostDto> CalculateEmbeddingTotalCostAsync(EmbeddingLogs log);
        // total cost of all embedding logs
        Task<IEnumerable<EmbeddingCostDto>> CalculateAllEmbeddingTotalCostAsync();

        // dashboard
        Task<CostDashBoardDto> GetCostDashBoardAsync();

        Task<IEnumerable<UserCostSummaryDto>> GetCostsByUserAsync();
    }
} 