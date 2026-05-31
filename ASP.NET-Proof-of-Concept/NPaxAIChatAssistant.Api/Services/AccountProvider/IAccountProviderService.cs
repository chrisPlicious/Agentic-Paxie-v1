using NPaxAIChatAssistant.Api.Dtos;

namespace NPaxAIChatAssistant.Api.Services.AccountProvider
{
    public interface IAccountProviderService
    {
        Task<AccountProviderResponse?> AddAsync(AccountProviderDto data);
        Task<AccountProviderUpdateDto> UpdateAsync(AccountProviderUpdateDto data);
        Task<IEnumerable<AccountProviderResponse>> GetAllAsync();
        Task<AccountProviderUpdateDto?> GetByIdAsync(int Id);

        Task<AccountProviderUpdateDto> UpdateServiceImplementation(AccountProviderUpdateImplementationDto data);
        Task<bool> SoftDeleteAsync(AccountProviderDeleteDto data);
    }
}
