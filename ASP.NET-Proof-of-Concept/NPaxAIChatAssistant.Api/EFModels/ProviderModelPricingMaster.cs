using System.ComponentModel;

namespace NPaxAIChatAssistant.Api.EFModels
{
    public class ProviderModelPricingMaster
    {
        public int Id { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public double InputPricePerMillionToken { get; set; }
        public double CachedInputPricePerMillionToken { get; set; }
        public double OutputPricePerMillionToken { get; set; }

        [DefaultValue(1)]
        public int ServiceProviderId { get; set; }
        public bool IsDeleted { get; set; } = false;
        public ServiceProvider? ServiceProvider { get; set; }
    }
}
