namespace NPaxAIChatAssistant.Api.Dtos
{
    public class CostingDtos
    {
        public class QueryCostDto
        {
            public int QueryLogId { get; set; }
            public string AnsweringModel { get; set; } = string.Empty;
            public string ReflectionModel { get; set; } = string.Empty;
            public double AnsweringCost { get; set; }
            public double ReflectionCost { get; set; }
            public double AnsweringTotalInputToken { get; set; }
            public double AnswerTotalOutputToken { get; set; }
            public double ReflectionTotalInputToken { get; set; }
            public double ReflectionTotalOutputToken { get; set; }
            public double AnsweringModelTotalTokens { get; set; }
            public double ReflectionModelTotalTokenUsage { get; set; }
            public double TotalTokensUsed { get; set; }
            public double TotalQueryCost { get; set; }
            public DateTime TimeStamp { get; set; }
            public string UserQuery { get; set; } = string.Empty;
            public bool IsWebSearch { get; set; }
        }

        public class EmbeddingCostDto
        {
            public int EmbeddingLogId { get; set; }
            public string LLMModel { get; set; } = string.Empty;
            public string EmbeddingModel { get; set; } = string.Empty;
            public double LLMCost { get; set; }
            public double EmbeddingProviderCost { get; set; }
            public double IngestionTotalCost { get; set; }
        }

        public class CostDashBoardDto
        {
            public double TotalIngestionCost { get; set; }
            public double TotalQueryCost { get; set; }
            public double AverageQueryCost { get; set; }
            public double AverageIngestionCost { get; set; }
            public int TotalQueryCount { get; set; }
            public int TotalEmbeddingCount { get; set; }
            public double GrandTotalCost { get; set; }
            public double TotalRunningCost { get; set; }
            public double AverageRunningCost { get; set; }
            public double TotalTokenUsage { get; set; }
        }

        public class UserCostSummaryDto
        {
            public string UserId { get; set; } = string.Empty;
            public int QueryCount { get; set; }
            public double TotalTokenUsage { get; set; }
            public double TotalQueryCost { get; set; }
            public double AverageCostPerQuery { get; set; }
        }
    }
}
