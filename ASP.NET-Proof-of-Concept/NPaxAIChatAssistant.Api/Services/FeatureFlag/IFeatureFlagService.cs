namespace NPaxAIChatAssistant.Api.Services.FeatureFlag
{
    using NPaxAIChatAssistant.Api.EFModels;
    public interface IFeatureFlagService
    {
        Task<bool> IsEnabledAsync(string name);
        Task<IEnumerable<FeatureFlag>> GetAllAsync();
        Task CreateAsync(string name, bool isEnabled, string? updatedBy);
        Task ToggleAsync(string name, bool isEnabled, string? updatedBy);
        Task DeleteAsync(string name);
    }
}
