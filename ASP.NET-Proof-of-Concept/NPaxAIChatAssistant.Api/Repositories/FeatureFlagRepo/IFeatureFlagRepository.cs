using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.FeatureFlagRepo
{
    public interface IFeatureFlagRepository : IGenericRepository<FeatureFlag>
    {
        Task<FeatureFlag?> GetByNameAsync(string name);
        Task DeleteAsync(FeatureFlag flag);
    }
}
