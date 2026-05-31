using NPaxAIChatAssistant.Api.Dtos;

namespace NPaxAIChatAssistant.Api.Services.Document
{
    public interface IDocumentServices
    {
        Task<DocumentResponse> AddWithTagsAsync(DocumentRequest document);
        Task<bool> DeleteDocumentAsync(int id);
        Task<IEnumerable<EFModels.Document>> GetAllFilteredDocumentsWithTags(bool isProductTag, string productName, int pageNumber, int pageSize = 10);
        Task<IEnumerable<EFModels.Document>> SearchDocument(bool isProductTag, string searchParam);
        Task<int> GetDocumentCountAsync(bool isProductTag, string productName);
        Task<EFModels.Document> GetDocumentByFileNameAsync(string fileName);
        Task UpdateIngestionStatusAsync(int documentId, IngestionResultDto result);
    }
}
