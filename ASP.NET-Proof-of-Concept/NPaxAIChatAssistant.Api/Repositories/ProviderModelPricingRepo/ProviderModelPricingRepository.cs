using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.ProviderModelPricingRepo
{
    public class ProviderModelPricingRepository : GenericRepository<ProviderModelPricingMaster>, IProviderModelPricingRepository
    {
        public ProviderModelPricingRepository(AppDbContext context) : base(context) { }
        public async Task<ProviderModelPricingMaster?> GetPricingAsync(string modelName, int serviceProviderId)
        {
            return await _context.Set<ProviderModelPricingMaster>()
                .FirstOrDefaultAsync(p =>
                    p.ModelName == modelName &&
                    p.ServiceProviderId == serviceProviderId);
        }

        public async Task<ProviderModelPricingMaster?> GetPricingNoTrackingAsync(string modelName, int serviceProviderId)
        {
            return await _context.Set<ProviderModelPricingMaster>()
                .AsNoTracking()
                .FirstOrDefaultAsync(p =>
                    p.ModelName == modelName &&
                    p.ServiceProviderId == serviceProviderId);
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            ProviderModelPricingMaster? deleteEntity = await GetByIdAsync(id);
            if (deleteEntity is null)
            {
                throw new Exception("Entity not found");
            }
            deleteEntity.IsDeleted = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
