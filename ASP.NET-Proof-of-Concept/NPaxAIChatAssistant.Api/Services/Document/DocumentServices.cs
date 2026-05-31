using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.EFModels;
using NPaxAIChatAssistant.Api.Repositories.DocumentRepo;
using NPaxAIChatAssistant.Api.Repositories.DocumentTagRepo;
using NPaxAIChatAssistant.Api.Repositories.GenericRepo;

namespace NPaxAIChatAssistant.Api.Services.Document
{
    public class DocumentServices : IDocumentServices
    {
        private IDocumentRepository _documentRepo;
        private IDocumentTagRepository _tagRepo;

        public DocumentServices(IDocumentRepository docRepo, IDocumentTagRepository tagRepo)
        {
            _documentRepo = docRepo;
            _tagRepo = tagRepo;
        }

        public async Task<DocumentResponse> AddWithTagsAsync(DocumentRequest document)
        {
            try
            {
                DocumentTags tag = await _tagRepo.GetByIdAsync(document.DocumentTagsId) ?? throw new Exception("Tag not found... Invalid Tag");
                EFModels.Document? entity = await _documentRepo.AddAsync(new EFModels.Document
                {
                    FileName = document.FileName,
                    ProductName = document.ProductName,
                    DocumentType = document.DocumentType,
                    DocumentTagsId = document.DocumentTagsId,
                    Data = document.Data,
                    Uploaded = document.Uploaded,
                    IsSensitive = document.IsSensitive,
                    DocumentTag = tag,
                });
                return new DocumentResponse("Document added successfully.", entity.DocumentId);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<EFModels.Document>> GetAllFilteredDocumentsWithTags(bool isProductTag, string productName, int pageNumber, int pageSize = 10)
        {
            try
            {
                return await _documentRepo.GetAllPagedDocumentsWithTags(isProductTag, productName, pageNumber, pageSize);
 
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            } 

        }

        public async Task<bool> DeleteDocumentAsync(int id)
        {
            try
            {
                await _documentRepo.DeleteDocument(id);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<EFModels.Document>> SearchDocument(bool isProductTag, string searchParam)
        {
            try
            {
                return await _documentRepo.SearchDocument(isProductTag, searchParam);
            }
            catch( Exception ex )
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<int> GetDocumentCountAsync(bool isProductTag, string productName)
        {
            try
            {
                return await _documentRepo.GetDocumentCountAsync(isProductTag, productName);
            } catch( Exception ex )
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<EFModels.Document> GetDocumentByFileNameAsync(string fileName)
        {
            try
            {
                return await _documentRepo.GetDocumentByFileName(fileName);
            }
            catch (Exception ex )
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task UpdateIngestionStatusAsync(int documentId, IngestionResultDto result)
        {
            try
            {
                EFModels.Document? doc = await _documentRepo.GetByIdAsync(documentId);
                if (doc is null) return;

                doc.OcrApplied = result.OcrApplied;
                doc.ConversionMethod = result.ConversionMethod;
                doc.VerificationStatus = result.VerificationStatus;
                doc.VerificationLog = result.Reason;

                await _documentRepo.UpdateAsync(doc);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}