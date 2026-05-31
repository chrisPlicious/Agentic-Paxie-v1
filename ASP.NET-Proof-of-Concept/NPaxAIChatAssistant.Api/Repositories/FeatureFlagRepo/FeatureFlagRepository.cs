using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.FeatureFlagRepo
{
    public class FeatureFlagRepository : GenericRepository<FeatureFlag>, IFeatureFlagRepository
    {
        public FeatureFlagRepository(AppDbContext context) : base(context) { }

        public async Task<FeatureFlag?> GetByNameAsync(string name)
        {
            return await _context.Set<FeatureFlag>()
                .FirstOrDefaultAsync(f => f.Name == name);
        }

        public async Task DeleteAsync(FeatureFlag flag)
        {
            _context.FeatureFlags.Remove(flag);
            await _context.SaveChangesAsync();
        }
    }
}
