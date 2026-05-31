using Microsoft.EntityFrameworkCore;
using NPaxAIChatAssistant.Api.Data;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.DocumentRepo
{
    public class DocumentRepository : GenericRepository<Document>, IDocumentRepository
    {
        public DocumentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Document>> GetAllPagedDocumentsWithTags(bool isProductTag, string productName, int pageNumber, int pageSize = 10) => await _context.Documents
                .Include(prop => prop.DocumentTag)
                .Where(doc => doc.DocumentTag != null && doc.DocumentTag.IsProductTag == isProductTag && doc.ProductName == productName)
                .OrderBy(doc => doc.Uploaded)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();


        public async Task DeleteDocument(int documentId)
        {
            _context.Remove(new Document { DocumentId = documentId });
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Document>> GetAllDocuments()
        {
            return await _context.Documents.AsNoTracking().ToListAsync();
        }

        public async Task GetDocumentByTitle(string title) => await _context.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.FileName == title);

        public async Task<IEnumerable<EFModels.Document>> SearchDocument(bool isProductTag, string searchParam) {
            return await _context.Documents
                                .AsNoTrackingWithIdentityResolution()
                                .Include(prop => prop.DocumentTag)
                                .Where(b => b.DocumentTag != null && b.DocumentTag.IsProductTag.Equals(isProductTag) && EF.Functions.Like(b.FileName.ToLower(), $"%{searchParam.ToLower()}%"))
                                .ToListAsync();
        }
        
        public async Task<int> GetDocumentCountAsync(bool isProductTag, string productName)
        {
            return await _context.Documents
                .Include(doc => doc.DocumentTag)
                .Where(doc => doc.DocumentTag != null &&
                              doc.DocumentTag.IsProductTag == isProductTag &&
                              doc.ProductName == productName)
                .CountAsync();
        }

        public async Task<EFModels.Document> GetDocumentByFileName(string fileName)
        {
            return await _context.Documents.FirstOrDefaultAsync(d => d.FileName == fileName);
        }
    }
}
