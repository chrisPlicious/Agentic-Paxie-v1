using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.Enums;
using NPaxAIChatAssistant.Api.Repositories.AccountProviderRepo;
using NPaxAIChatAssistant.Api.Repositories.ProviderRepo;
using NPaxAIChatAssistant.Api.Services.Encryption;

namespace NPaxAIChatAssistant.Api.Services.AccountProvider
{
    public class AccountProviderService : IAccountProviderService
    {
        private IAccountProviderRepository _repository;
        private IProviderRepository _provider;

        public AccountProviderService(IAccountProviderRepository repository, IProviderRepository provider)
        {
            _repository = repository;
            _provider = provider;
        }
        public async Task<AccountProviderResponse?> AddAsync(AccountProviderDto data)
        {
            EFModels.ServiceProvider provider = await _provider.GetProviderByName(data.ServiceProvider) ?? throw new Exception("AI Service Provider not found");
            EFModels.AccountProvider response = await _repository.AddAsync(new EFModels.AccountProvider
            {
                ApiKey = data.ApiKey,
                ModelName = data.ModelName,
                Temperature = data.Temperature,
                IsActive = data.IsActive,
                ServiceProviderId = provider.Id,
                ApiEndpoint = data.Endpoint,
                ApiVersion = data.ApiVersion,
                ModelType = data.ModelType
            });
            return new AccountProviderResponse(response.Id, provider.Name
                , response.ModelName, response.Temperature, response.IsImplemented, response.IsActive, response.ModelType);
        }

        public async Task<IEnumerable<AccountProviderResponse>> GetAllAsync()
        {
            return (await _repository.GetAllProviderWithIdentity()).Select( b => new AccountProviderResponse(b.Id, b.Provider!.Name, b.ModelName, b.Temperature, b.IsImplemented, b.IsActive, b.ModelType));
        }

        public async Task<AccountProviderUpdateDto?> GetByIdAsync(int Id)
        {
            EFModels.AccountProvider accountProviders = await _repository.GetAccountProviderWithIdentity(Id) ?? throw new Exception("Account Credential - Model and Service not found");
            return new AccountProviderUpdateDto(accountProviders.Id, accountProviders.ApiKey, accountProviders.ModelName, accountProviders.Temperature, accountProviders.IsImplemented,
                accountProviders.IsActive, accountProviders.Provider?.Name ?? throw new Exception("AI Service Provider not found")
                , accountProviders.ApiEndpoint,accountProviders.ApiVersion, accountProviders.ModelType);
        }

        public async Task<AccountProviderUpdateDto> UpdateAsync(AccountProviderUpdateDto data)
        {
            EFModels.AccountProvider provider = await _repository.GetAccountProviderWithIdentity(data.Id) ?? throw new Exception("AI Service Provider not found");
            EFModels.AccountProvider response = await _repository.UpdateAsync(new EFModels.AccountProvider
            {
                Id = provider.Id,
                ApiKey = data.ApiKey,
                ModelName = data.ModelName,
                Temperature = data.Temperature,
                IsActive = data.IsActive,
                ServiceProviderId = provider.ServiceProviderId,
                ApiEndpoint = data.Endpoint, 
                ApiVersion = data.ApiVersion,
                ModelType = data.ModelType
            });
            return new AccountProviderUpdateDto(response.Id, response.ApiKey, response.ModelName, response.Temperature, response.IsImplemented, 
                response.IsActive, provider.Provider?.Name ?? throw new Exception("AI Service Provider not found")
                , response.ApiEndpoint, response.ApiVersion, response.ModelType);
        }

        public async Task<AccountProviderUpdateDto> UpdateServiceImplementation(AccountProviderUpdateImplementationDto data)
        {
            EFModels.AccountProvider? response = await _repository.GetTrackedAccountProviderWithIdentity(data.Id)
                ?? throw new Exception("Service model not found");

            // only disable models of the same type
            IEnumerable<EFModels.AccountProvider> implementedModels = await _repository.GetImplementedModel(response.ModelType);
            foreach (EFModels.AccountProvider model in implementedModels)
                model.IsImplemented = false;

            response.IsImplemented = data.IsImplemented;
            await _repository.ContextSaveChangesAsync();

            return new AccountProviderUpdateDto(response.Id, response.ApiKey, response.ModelName,
                response.Temperature, response.IsImplemented, response.IsActive,
                response.Provider?.Name ?? throw new Exception("AI Service Provider not found"),
                response.ApiEndpoint, response.ApiVersion, response.ModelType);
        }

        public async Task<bool> SoftDeleteAsync(AccountProviderDeleteDto data)
        {
            EFModels.AccountProvider credentials = await _repository.GetByIdAsync(data.Id) ?? throw new Exception("Account Provider not found");
            credentials.IsActive = data.IsActive;
            await _repository.ContextSaveChangesAsync();
            return true;
        }

        public async Task<List<EFModels.AccountProvider>> GetAnsweringModels()
        {
            return await _repository.GetModelsByType(ModelType.Answering);
        }

        public async Task<List<EFModels.AccountProvider>> GetReflectionModels()
        {
            return await _repository.GetModelsByType(ModelType.Reflection);
        }
    }
}
