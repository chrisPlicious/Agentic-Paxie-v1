using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Enums;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;
namespace NPaxAIChatAssistant.Api.Repositories.AccountProviderRepo
{
    public interface IAccountProviderRepository : IGenericRepository<AccountProvider>
    {
        Task<IEnumerable<AccountProvider>> GetAllProviderWithIdentity();
        Task<AccountProvider?> GetAccountProviderWithIdentity(int Id);
        Task<AccountProvider?> UpdateImplementation(AccountProvider data);
        Task<IEnumerable<AccountProvider>> GetImplementedModel();
        Task<AccountProvider?> GetTrackedAccountProviderWithIdentity(int Id);
        Task<List<AccountProvider>> GetModelsByType(ModelType type);
        Task<IEnumerable<AccountProvider>> GetImplementedModel(ModelType type);
    }
}
