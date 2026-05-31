using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using System.Security.Cryptography;

namespace NPaxAIChatAssistant.Api.Repositories.EncryptionRepo
{
    public class EncryptionRepository : IEncryptionRepository
    {
        private AppDbContext _context;
        public EncryptionRepository(AppDbContext db)
        {
            _context = db;
            GenerateKey();
        }

        public void GenerateKey()
        {
            IEnumerable<EFModels.Key> response =  _context.Keys.ToList();
            if (!response.Any())
            {
                KeyGenerationProcess();
                return;
            }
        }

        private void KeyGenerationProcess()
        {
            using (RSA data = RSA.Create())
            {
                string publicKey = Convert.ToBase64String(data.ExportSubjectPublicKeyInfo());
                string privateKey = Convert.ToBase64String(data.ExportPkcs8PrivateKey());
                _context.Add(new EFModels.Key
                {
                    PublicKey = publicKey,
                    PrivateKey = privateKey,
                    LastUpdated = DateOnly.FromDateTime(DateTime.Now)
                });
                _context.SaveChanges();
            }
        }

        public async Task<string?> GetPrivateKey()
        {
            return (await _context.Keys.FirstOrDefaultAsync())?.PrivateKey;
        }

        public async Task<string?> GetPublicKey()
        {
            return (await _context.Keys.FirstOrDefaultAsync())?.PublicKey;
        }
    }
}
