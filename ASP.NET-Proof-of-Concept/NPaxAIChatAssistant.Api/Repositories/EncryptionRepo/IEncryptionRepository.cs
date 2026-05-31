namespace NPaxAIChatAssistant.Api.Repositories.EncryptionRepo
{
    public interface IEncryptionRepository
    {
        void GenerateKey();
        Task<string?> GetPublicKey();
        Task<string?> GetPrivateKey();
    }
}
