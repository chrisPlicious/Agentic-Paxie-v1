using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.EmbeddingLogRepo;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;
using NPaxAIChatAssistant.Api.Repositories.ProviderModelPricingRepo;
using NPaxAIChatAssistant.Api.Repositories.QueryLogRepo;
using System.Threading.Tasks;
using static NPaxAIChatAssistant.Api.Dtos.CostingDtos;

namespace NPaxAIChatAssistant.Api.Services.Costing
{
    public class CostingService : ICostingService
    {
        private readonly IProviderModelPricingRepository _pricingRepository;
        private readonly IQueryLogRepository _queryLogRepo;
        private readonly IEmbeddingLogRepository _embeddingLogRepo;

        public CostingService(
            IProviderModelPricingRepository pricingRepository,
            IQueryLogRepository queryLogRepo,
            IEmbeddingLogRepository embeddingLogRepo)
        {
            _pricingRepository = pricingRepository;
            _queryLogRepo = queryLogRepo;
            _embeddingLogRepo = embeddingLogRepo;
        }
        // ----- QUERY LOG COST LOGIC -----
        // answering model cost
        public async Task<double> CalculateAnsweringCostAsync(QueryLog log)
        {
            if (log.ServiceProviderId == null)
            {
                return 0;
            }

            var pricing = await _pricingRepository.GetPricingNoTrackingAsync(
                log.AnsweringModel,
                log.ServiceProviderId.Value);

            if (pricing == null)
            {
                return 0;
            }

            var inputCost = 
                (log.AnsweringTotalInputToken / 1_000_000d) 
                * pricing.InputPricePerMillionToken;

            var outputCost = 
                (log.AnsweringTotalOutputToken / 1_000_000d) 
                * pricing.OutputPricePerMillionToken;

            return inputCost + outputCost;
        }

        // reflection model cost
        public async Task<double> CalculateReflectionCostAsync(QueryLog log)
        {
            if (log.ReflectionProviderId == null)
            {
                return 0;
            }

            var pricing = await _pricingRepository.GetPricingNoTrackingAsync(
                log.ReflectionModel,
                log.ReflectionProviderId.Value);

            if (pricing == null)
            {
                return 0;
            }

            var inputCost =
                (log.ReflectionTotalInputToken / 1_000_000d)
                * pricing.InputPricePerMillionToken;

            var outputCost =
                (log.ReflectionTotalOutputToken / 1_000_000d)
                * pricing.OutputPricePerMillionToken;

            return inputCost + outputCost;
        }

        // total cost for one query
        public async Task<QueryCostDto> CalculateQueryTotalCostAsync(QueryLog log)
        {
            var answeringCost = await CalculateAnsweringCostAsync(log);
            var reflectionCost = await CalculateReflectionCostAsync(log);

            return new QueryCostDto
            {
                QueryLogId = log.Id,
                AnsweringModel = log.AnsweringModel,
                ReflectionModel = log.ReflectionModel,
                AnsweringCost = answeringCost,
                ReflectionCost = reflectionCost,
                AnsweringTotalInputToken = log.AnsweringTotalInputToken,
                AnswerTotalOutputToken = log.AnsweringTotalOutputToken,
                ReflectionTotalInputToken = log.ReflectionTotalInputToken,
                ReflectionTotalOutputToken = log.ReflectionTotalOutputToken,
                TotalQueryCost = answeringCost + reflectionCost
            };
        }

        // total cost for all queries
        public async Task<IEnumerable<QueryCostDto>> CalculateAllQueriesTotalCostAsync()
        {
            IEnumerable<QueryLog> logs = await _queryLogRepo.GetAllAsync();
            var result = new List<QueryCostDto>();
            logs = logs.OrderByDescending(log => log.TimeStamp).Take(10); // limit to recent 100 for performance
            foreach (var log in logs)
            {
                result.Add(await CalculateQueryCostByIdAsync(log.Id));
            }

            return result;
        }

        // cost for one query by id
        public async Task<QueryCostDto> CalculateQueryCostByIdAsync(int queryLogId)
        {
            var log = await _queryLogRepo.GetByIdAsync(queryLogId)
                ?? throw new Exception("Query log not found");

            var answeringCost = await CalculateAnsweringCostAsync(log);
            var reflectionCost = await CalculateReflectionCostAsync(log);

            var totalTokensUsed = log.AnsweringTotalInputToken +
                                log.AnsweringTotalOutputToken +
                                log.ReflectionTotalInputToken +
                                log.ReflectionTotalOutputToken;

            var answeringModelTotalTokens = log.AnsweringTotalInputToken +
                                            log.AnsweringTotalOutputToken;

            var reflectionTotalTokenUsage = log.ReflectionTotalInputToken + log.ReflectionTotalOutputToken;

            bool isWeb = log.AIResponse.StartsWith("[From the Internet]");
            log.IsWebSearch = isWeb;

            return new QueryCostDto
            {
                QueryLogId = log.Id,
                AnsweringModel = log.AnsweringModel,
                ReflectionModel = log.ReflectionModel,
                AnsweringCost = answeringCost,
                ReflectionCost = reflectionCost,
                AnsweringTotalInputToken = log.AnsweringTotalInputToken,
                AnswerTotalOutputToken = log.AnsweringTotalOutputToken,
                ReflectionTotalInputToken = log.ReflectionTotalInputToken,
                ReflectionTotalOutputToken = log.ReflectionTotalOutputToken,
                ReflectionModelTotalTokenUsage = reflectionTotalTokenUsage,
                AnsweringModelTotalTokens = answeringModelTotalTokens,
                TotalTokensUsed = totalTokensUsed,
                TotalQueryCost = answeringCost + reflectionCost,
                TimeStamp = log.TimeStamp,
                UserQuery = log.UserQuery,
                IsWebSearch = log.IsWebSearch
            };
        }



        // ----- EMBEDDING LOG COST LOGIC -----
        // llm provider cost
        public async Task<double> CalculateLLMCostAsync(EmbeddingLogs log)
        {
            if (log.LLMProviderId == 0)
            {
                return 0;
            }

            var pricing = await _pricingRepository.GetPricingNoTrackingAsync(
                log.LLMModel,
                log.LLMProviderId);

            if (pricing == null)
            {
                return 0;
            }

            var inputCost =
                (log.ImageTextTokenInput / 1_000_000d)
                * pricing.InputPricePerMillionToken;

            var outputCost =
                (log.ImageTextTokenOutput / 1_000_000d)
                * pricing.OutputPricePerMillionToken;

            return inputCost + outputCost;
        }

        // embedding provider cost
        public async Task<double> CalculateEmbeddingProviderCostAsync(EmbeddingLogs log)
        {
            if (log.EmbeddingProviderId == 0)
            {
                return 0;
            }

            var pricing = await _pricingRepository.GetPricingNoTrackingAsync(
                log.EmbeddingModel,
                log.EmbeddingProviderId);

            if (pricing == null)
            {
                return 0;
            }

            // cost = output tokens (vector representation)
            var cost = (log.TextTokenCount / 1_000_000d) * pricing.InputPricePerMillionToken;
            return cost;
        }

        // total embedding cost for one log
        public async Task<EmbeddingCostDto> CalculateEmbeddingTotalCostAsync(EmbeddingLogs log)
        {
            var llmCost = await CalculateLLMCostAsync(log);
            var embeddingCost = await CalculateEmbeddingProviderCostAsync(log);

            return new EmbeddingCostDto
            {
                EmbeddingLogId = log.Id,
                LLMModel = log.LLMModel,
                EmbeddingModel = log.EmbeddingModel,
                LLMCost = llmCost,
                EmbeddingProviderCost = embeddingCost,
                IngestionTotalCost = llmCost + embeddingCost
            };
        }

        // total costs for all embedding logs
        public async Task<IEnumerable<EmbeddingCostDto>> CalculateAllEmbeddingTotalCostAsync()
        {
            var logs = await _embeddingLogRepo.GetAllAsync();
            var result = new List<EmbeddingCostDto>();

            foreach (var log in logs)
            {
                result.Add(await CalculateEmbeddingTotalCostAsync(log));
            }

            return result;
        }

        // data to display on dashboard
        public async Task<CostDashBoardDto> GetCostDashBoardAsync()
        {
            // get all logs
            var queryLogs = await _queryLogRepo.GetAllAsync();
            var emebeddingLogs = await _embeddingLogRepo.GetAllAsync();

            double totalQueryCost = 0;
            double totalIngestionCost = 0;
            double totalTokenUsage = 0;

            // calculate running cost
            foreach (var query in queryLogs)
            {
                var costDto = await CalculateQueryTotalCostAsync(query);
                totalQueryCost += costDto.TotalQueryCost;

                totalTokenUsage += query.AnsweringTotalInputToken +
                                    query.AnsweringTotalOutputToken +
                                    query.ReflectionTotalInputToken +
                                    query.ReflectionTotalOutputToken;
            }

            // calculate ingestion cost
            foreach (var embedding in emebeddingLogs)
            {
                var costDto = await CalculateEmbeddingTotalCostAsync(embedding);
                totalIngestionCost += costDto.IngestionTotalCost;

                totalTokenUsage += embedding.ImageTextTokenInput +
                                    embedding.ImageTextTokenOutput +
                                    embedding.TextTokenCount;
            }

            var queryCount = queryLogs.Count();
            var embeddingCount = emebeddingLogs.Count();

            var averageQueryCost = queryCount == 0 ? 0 : totalQueryCost / queryCount;
            var averageIngestionCost = embeddingCount == 0 ? 0 : totalIngestionCost / embeddingCount;

            var grandTotalCost = totalQueryCost + totalIngestionCost;

            return new CostDashBoardDto
            {
                TotalQueryCost = totalQueryCost,
                TotalIngestionCost = totalIngestionCost,
                AverageQueryCost = averageQueryCost,
                AverageIngestionCost = averageIngestionCost,
                TotalQueryCount = queryCount,
                TotalEmbeddingCount = embeddingCount,
                GrandTotalCost = grandTotalCost,
                TotalTokenUsage = totalTokenUsage,
            };
        }

        public async Task<IEnumerable<UserCostSummaryDto>> GetCostsByUserAsync()
        {
            var logs = await _queryLogRepo.GetAllAsync();
            var allPricing = (await _pricingRepository.GetAllAsync()).ToList();

            var pricingLookup = allPricing.ToDictionary(
                p => (p.ModelName, p.ServiceProviderId),
                p => p);

            var grouped = logs.GroupBy(log =>
                string.IsNullOrWhiteSpace(log.UserId) ? "guest" : log.UserId);

            var result = new List<UserCostSummaryDto>();
            foreach (var group in grouped)
            {
                double totalCost = 0;
                double totalTokens = 0;

                foreach (var log in group)
                {
                    double answeringCost = 0;
                    double reflectionCost = 0;

                    if (log.ServiceProviderId != null &&
                        pricingLookup.TryGetValue((log.AnsweringModel, log.ServiceProviderId.Value), out var ansPricing))
                    {
                        answeringCost = (log.AnsweringTotalInputToken / 1_000_000d) * ansPricing.InputPricePerMillionToken
                                      + (log.AnsweringTotalOutputToken / 1_000_000d) * ansPricing.OutputPricePerMillionToken;
                    }

                    if (log.ReflectionProviderId != null &&
                        pricingLookup.TryGetValue((log.ReflectionModel, log.ReflectionProviderId.Value), out var refPricing))
                    {
                        reflectionCost = (log.ReflectionTotalInputToken / 1_000_000d) * refPricing.InputPricePerMillionToken
                                       + (log.ReflectionTotalOutputToken / 1_000_000d) * refPricing.OutputPricePerMillionToken;
                    }

                    totalCost += answeringCost + reflectionCost;
                    totalTokens += log.AnsweringTotalInputToken + log.AnsweringTotalOutputToken
                                 + log.ReflectionTotalInputToken + log.ReflectionTotalOutputToken;
                }

                int count = group.Count();
                result.Add(new UserCostSummaryDto
                {
                    UserId = group.Key,
                    QueryCount = count,
                    TotalTokenUsage = totalTokens,
                    TotalQueryCost = totalCost,
                    AverageCostPerQuery = count == 0 ? 0 : totalCost / count,
                });
            }

            return result.OrderByDescending(r => r.TotalQueryCost);
        }
    }
}
