using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.ProviderRepo
{
    public interface IProviderRepository : IGenericRepository<EFModels.ServiceProvider>
    {
        Task<EFModels.ServiceProvider?> GetProviderByName(string providerName);
        Task<EFModels.ServiceProvider?> GetProviderByNameWithAccounts(string providerName);
    }

}
