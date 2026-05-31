
using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.Repositories.EncryptionRepo;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NPaxAIChatAssistant.Api.Services.Encryption
{
    public class EncryptionService : IEncryptionService
    {
        private IEncryptionRepository _repository;

        public EncryptionService(IEncryptionRepository repo) => _repository = repo;

        public async Task<string> DecryptData(string data)
        {
            using (RSA decryptor = RSA.Create())
            {
                decryptor.ImportPkcs8PrivateKey(Convert.FromBase64String(await _repository.GetPrivateKey() ?? throw new Exception("Key not found")) , out _);
                byte[] dataBytes = Convert.FromBase64String(data);
                byte[] decryptedData = decryptor.Decrypt(dataBytes, RSAEncryptionPadding.OaepSHA256);
                return Encoding.UTF8.GetString(decryptedData);
            }
        }

        public async Task<string> EncryptData(string data)
        {
            using (RSA encryptor = RSA.Create())
            {
                encryptor.ImportSubjectPublicKeyInfo(Convert.FromBase64String(await _repository.GetPublicKey() ?? throw new Exception("Key not found")), out _);
                byte[] databytes = Encoding.UTF8.GetBytes(data);
                byte[] encryptedData = encryptor.Encrypt(databytes, RSAEncryptionPadding.OaepSHA256);
                return Convert.ToBase64String(encryptedData);
            }
        }
    }
}
