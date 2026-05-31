namespace NPaxAIChatAssistant.Api.Services.Encryption
{
    public interface IEncryptionService
    {
        Task<string> EncryptData(string data);
        Task<string> DecryptData(string data);
    }
}
