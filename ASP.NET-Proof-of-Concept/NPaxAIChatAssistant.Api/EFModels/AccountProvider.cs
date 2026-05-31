using NPaxAIChatAssistant.Api.Enums;

namespace NPaxAIChatAssistant.Api.EFModels
{
    public class AccountProvider
    {
        public int Id { get; set; }
        public string ApiKey { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public string? ApiVersion { get; set; } 
        public string? ApiEndpoint { get; set; } 
        public bool IsImplemented { get; set; } = false;
        public bool IsActive { get; set; }
        public int? ServiceProviderId { get; set; }
        public ServiceProvider? Provider { get; set; }
        public ModelType ModelType { get; set; }
    }
}
