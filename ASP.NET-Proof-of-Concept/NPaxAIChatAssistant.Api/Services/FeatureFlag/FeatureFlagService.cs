using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.FeatureFlagRepo;
using NPaxAIChatAssistant.Api.Services.FeatureFlag;

public class FeatureFlagService : IFeatureFlagService
{
    private readonly IFeatureFlagRepository _repo;

    public FeatureFlagService(IFeatureFlagRepository repo)
    {
        _repo = repo;
    }

    public async Task<bool> IsEnabledAsync(string name)
    {
        var flag = await _repo.GetByNameAsync(name);
        return flag?.IsEnabled ?? false;
    }

    public async Task<IEnumerable<FeatureFlag>> GetAllAsync()
        => await _repo.GetAllAsync();

    public async Task CreateAsync(string name, bool isEnabled, string? updatedBy)
    {
        var existing = await _repo.GetByNameAsync(name);
        if (existing != null)
            throw new Exception("Feature flag already exists.");

        await _repo.AddAsync(new FeatureFlag
        {
            Name = name,
            IsEnabled = isEnabled,
            UpdatedAt = DateTime.UtcNow,
            UpdatedBy = updatedBy
        });
    }

    public async Task ToggleAsync(string name, bool isEnabled, string? updatedBy)
    {
        var flag = await _repo.GetByNameAsync(name)
            ?? throw new Exception("Feature flag not found.");

        flag.IsEnabled = isEnabled;
        flag.UpdatedAt = DateTime.UtcNow;
        flag.UpdatedBy = updatedBy;

        await _repo.UpdateAsync(flag);
    }

    public async Task DeleteAsync(string name)
    {
        var flag = await _repo.GetByNameAsync(name)
            ?? throw new Exception("Feature flag not found.");

        await _repo.DeleteAsync(flag);
    }
}