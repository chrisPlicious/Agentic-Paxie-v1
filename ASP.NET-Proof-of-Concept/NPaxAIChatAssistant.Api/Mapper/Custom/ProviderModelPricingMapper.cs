using NPaxAIChatAssistant.Api.Dtos;

namespace NPaxAIChatAssistant.Api.Mapper.Custom
{
    public static class ProviderModelPricingMapper
    {
        public static ProviderModelPricingResponse ConvertToDto(this EFModels.ProviderModelPricingMaster data) => new(data.Id, data.ModelName
            , data.InputPricePerMillionToken, data.CachedInputPricePerMillionToken, data.OutputPricePerMillionToken, data.ServiceProviderId);

        public static IEnumerable<ProviderModelPricingResponse> ConvertToDto(this IEnumerable<EFModels.ProviderModelPricingMaster> data) => data.Select(d => d.ConvertToDto());
    }
}
