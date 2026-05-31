using System.ComponentModel;

namespace NPaxAIChatAssistant.Api.EFModels
{
    public class EmbeddingLogs
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string DocumentName { get; set; } = string.Empty;
        public string EmbeddingModel { get; set; } = string.Empty;   
        public string LLMModel { get; set; } = string.Empty;    
        public double TextTokenCount { get; set; }
        public double ImageTextTokenInput { get; set; }
        public double ImageTextTokenOutput { get; set; }
        public int LLMProviderId { get; set; }
        public ServiceProvider? LLMProvider { get; set; }
        public int EmbeddingProviderId { get; set; }
        public ServiceProvider? EmbeddingProvider { get; set; }
        public DateTime TimeStamp { get; set; }
        public bool OcrApplied { get; set; }
        public string ConversionMethod { get; set; } = "native";
        public string VerificationStatus { get; set; } = "Pending";
    }
}
