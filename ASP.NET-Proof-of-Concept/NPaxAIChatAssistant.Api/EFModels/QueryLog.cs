using NPaxAIChatAssistant.Api.Enums;

namespace NPaxAIChatAssistant.Api.EFModels
{
    public class QueryLog
    {
        public int Id { get; set; }
        public string UserQuery { get; set; } = string.Empty;
        public string AIResponse { get; set; } = string.Empty;
        public string AnsweringModel { get; set; } = string.Empty;
        public string ReflectionModel { get; set; } = string.Empty;
        public string NodeStage { get; set; } = string.Empty;
        public double AnsweringTotalInputToken { get; set; }
        public double AnsweringTotalOutputToken { get; set; }
        public double ReflectionTotalInputToken { get; set; }
        public double ReflectionTotalOutputToken { get; set; }
        public double TotalProcessingTime { get; set; }
        public double AnsweringTotalToolCalls { get; set; }
        public bool IsWebSearch { get; set; }
        public int? ServiceProviderId { get; set; }
        public DateTime TimeStamp { get; set; }
        public ServiceProvider? ServiceProvider { get; set; }
        public int? ReflectionProviderId { get; set; }
        public ServiceProvider? ReflectionProvider { get; set; }
        public string? UserId { get; set; }

    }
}
