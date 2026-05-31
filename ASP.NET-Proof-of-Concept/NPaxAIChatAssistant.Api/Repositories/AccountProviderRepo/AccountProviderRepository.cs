using Azure.Core.Pipeline;
using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Enums;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.AccountProviderRepo
{
    public class AccountProviderRepository : GenericRepository<AccountProvider>, IAccountProviderRepository
    {
        public AccountProviderRepository(AppDbContext db ) : base(db)
        {
        }

        public async Task<IEnumerable<AccountProvider>> GetAllProviderWithIdentity() =>
            await _context.AccountProviders
            .AsNoTrackingWithIdentityResolution()
            .Include(data => data.Provider)
            .ToListAsync();

        public async Task<AccountProvider?> GetAccountProviderWithIdentity(int Id)
        {
            return await _context.AccountProviders
            .AsNoTrackingWithIdentityResolution()
            .Include(data => data.Provider)
            .FirstOrDefaultAsync(item => item.Id == Id);
        }

        public async Task<AccountProvider?> UpdateImplementation(AccountProvider data)
        {
            _context.AccountProviders.Update(data);
            await _context.SaveChangesAsync();
            return data;
        }

        public async Task<IEnumerable<AccountProvider>> GetImplementedModel()
        {
            return await _context.AccountProviders
                .Where(item => item.IsImplemented)
                .ToListAsync();
        }

        public async Task<AccountProvider?> GetTrackedAccountProviderWithIdentity(int Id) =>  
            await _context.AccountProviders
                .Include(data => data.Provider)
                .FirstOrDefaultAsync(data => data.Id == Id);


        public async Task<List<AccountProvider>> GetModelsByType(ModelType type)
        {
            return await _context.AccountProviders
                .Where(x => x.ModelType == type)
                .ToListAsync();
        }

        public async Task<IEnumerable<AccountProvider>> GetImplementedModel(ModelType type) =>
            await _context.AccountProviders
                .Where(item => item.IsImplemented && item.ModelType == type)
                .ToListAsync();
    }
}
