using System.ComponentModel.DataAnnotations.Schema;

namespace NPaxAIChatAssistant.Api.EFModels
{
    public class ServiceProvider
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public ICollection<AccountProvider>? AccountProviders { get; set; }
        public ICollection<ProviderModelPricingMaster>? Pricing { get; set; }


        [InverseProperty("ServiceProvider")]
        public ICollection<QueryLog>? QueryAnsweringLogs { get; set; }

        [InverseProperty("ReflectionProvider")]
        public ICollection<QueryLog>? QueryReflectionQueryLogs { get; set; }

        [InverseProperty("EmbeddingProvider")]
        public ICollection<EmbeddingLogs>? EmbeddingLogs { get; set; }
        [InverseProperty("LLMProvider")]
        public ICollection<EmbeddingLogs>? EmbeddingLLMLogs { get; set; }
    }
}
