using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Repositories.DocumentRepo
{
    public interface IDocumentRepository : IGenericRepository<EFModels.Document>
    {
        Task<IEnumerable<Document>> GetAllPagedDocumentsWithTags(bool isProductTag, string productName, int pageNumber, int pageSize = 10);
        Task DeleteDocument(int documentId);
        Task<IEnumerable<EFModels.Document>> SearchDocument(bool isProductTag, string searchParam);
        Task<int> GetDocumentCountAsync(bool isProductTag, string productName);
        Task<EFModels.Document> GetDocumentByFileName(string fileName);
    }
}
