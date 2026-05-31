using System.ComponentModel;

namespace NPaxAIChatAssistant.Api.Dtos
{
    public sealed record ProviderModelPricingRequest(
        string ModelName, double InputPricePerMillionToken, double CachedinputPricePerMillionToken, double OutputPricePerMillionToken, int ServiceProviderId
        );

    public sealed record ProviderModelPricingResponse(
        int Id, string ModelName, double InputPricePerMillionToken, double CachedinputPricePerMillionToken, double OutputPricePerMillionToken, int ServiceProviderId
        );

    public sealed record ProviderModelPricingEditRequest(
        int Id, double InputPricePerMillionToken, double CachedinputPricePerMillionToken, double OutputPricePerMillionToken
        );
}
