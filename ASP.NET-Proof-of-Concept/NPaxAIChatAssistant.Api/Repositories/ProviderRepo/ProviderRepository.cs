using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.ProviderRepo
{
    public class ProviderRepository : GenericRepository<EFModels.ServiceProvider>, IProviderRepository
    {
        public ProviderRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<EFModels.ServiceProvider?> GetProviderByName(string providerName)
        {
            return await _context.ServiceProviders
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Name.Equals(providerName));
        }

        public async Task<EFModels.ServiceProvider?> GetProviderByNameWithAccounts(string providerName)
        {
            return await _context.ServiceProviders
                .AsNoTrackingWithIdentityResolution()
                .Include(prop => prop.AccountProviders)
                .FirstOrDefaultAsync(b => b.Name.Equals(providerName));
        }
    }
}
