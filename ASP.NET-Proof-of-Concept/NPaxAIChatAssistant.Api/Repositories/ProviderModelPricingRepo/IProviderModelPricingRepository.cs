using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.ProviderModelPricingRepo
{
    public interface IProviderModelPricingRepository: IGenericRepository<ProviderModelPricingMaster>
    {
        Task<ProviderModelPricingMaster?> GetPricingAsync(string modelName, int serviceProviderId);
        Task<ProviderModelPricingMaster?> GetPricingNoTrackingAsync(string modelName, int serviceProviderId);
        Task<bool> SoftDeleteAsync(int id);
    }
}
