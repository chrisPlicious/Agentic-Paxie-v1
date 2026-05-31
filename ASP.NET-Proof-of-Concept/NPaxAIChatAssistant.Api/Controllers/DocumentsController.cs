using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NPaxAIChatAssistant.Api.Dtos;
using NPaxAIChatAssistant.Api.Mapper.Custom;
using NPaxAIChatAssistant.Api.Repositories.DocumentRepo;
using NPaxAIChatAssistant.Api.Services.Document;
using System.Text.Json;

namespace NPaxAIChatAssistant.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentServices _docService;
        private readonly IHttpClientFactory _httpClientFactory;

        public DocumentsController(IDocumentServices docu, IHttpClientFactory httpClientFactory)
        {
            _docService = docu;
            _httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Adds a document to the database and triggers the AI ingestion pipeline.
        /// </summary>
        /// <param name="documentDto"></param>
        /// <returns></returns>
        [HttpPost("AddDocument")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> AddDocument(DocumentRequest documentDto)
        {
            try
            {
                DocumentResponse document = await _docService.AddWithTagsAsync(documentDto);

                // Fire ingestion pipeline in Python AI service
                IngestionResultDto? aiResult = null;
                try
                {
                    var httpClient = _httpClientFactory.CreateClient("python-ai");
                    var aiResponse = await httpClient.PostAsync($"/newDocument?id={document.Id}", null);

                    if (aiResponse.IsSuccessStatusCode)
                    {
                        aiResult = await aiResponse.Content.ReadFromJsonAsync<IngestionResultDto>();
                        if (aiResult is not null)
                        {
                            await _docService.UpdateIngestionStatusAsync(document.Id, aiResult);

                            // Verification failed — delete the saved document and reject the upload
                            if (aiResult.Status == "quarantined" || aiResult.Status == "error")
                            {
                                await _docService.DeleteDocumentAsync(document.Id);
                                return UnprocessableEntity(new
                                {
                                    message = "Document failed verification and was not accepted.",
                                    reason = aiResult.Reason,
                                    verificationStatus = aiResult.VerificationStatus
                                });
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"[DocumentsController] AI ingestion returned {aiResponse.StatusCode} for document {document.Id}");
                    }
                }
                catch (Exception aiEx)
                {
                    // AI ingestion failure is non-fatal — document is already saved; log and continue
                    Console.WriteLine($"[DocumentsController] AI ingestion error for document {document.Id}: {aiEx.Message}");
                }

                return Ok(new
                {
                    message = document.Message,
                    id = document.Id,
                    verificationStatus = aiResult?.VerificationStatus,
                    reason = aiResult?.Reason,
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Gets all documents from the database.
        /// </summary>
        /// <returns>Documents</returns>
        [HttpGet("GetDocuments")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> GetDocuments(bool IsProductTag, string ProductName, int PageNumber, int PageSize = 10)
        {
            try
            {
                return Ok((await _docService.GetAllFilteredDocumentsWithTags(IsProductTag, ProductName, PageNumber, PageSize)).ConvertToDto()); 
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("SearchDocument")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]        public async Task<IActionResult> SearchDocument(bool isProductTag, string SearchParam = "")
        {
            try
            {
                return Ok((await _docService.SearchDocument(isProductTag, SearchParam)).ConvertToDto());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        /// <summary>
        /// Document deletion by ID.
        /// </summary>
        /// <param name="documentID"></param>
        /// <returns></returns>
        [HttpDelete("{documentID}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> DeleteDocument(int documentID)
        {
            try
            {
                await _docService.DeleteDocumentAsync(documentID);
                return Ok("Document deleted successfully.");    
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Gets total document count for a specific product.
        /// </summary>
        [HttpGet("Count")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        public async Task<IActionResult> GetDocumentCount(bool isProductTag, string productName)
        {
            try
            {
                int count = await _docService.GetDocumentCountAsync(isProductTag, productName);

                return Ok(new
                {
                    ProductName = productName,
                    TotalDocuments = count
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{fileName}/download")]
        public async Task<IActionResult> DownloadDocument(string fileName)
        {
            try
            {
                var document = await _docService.GetDocumentByFileNameAsync(fileName);

                if (document == null)
                    return NotFound("Document not found.");

                string contentType = document.DocumentType switch
                {
                    Enums.FileType.PDF => "application/pdf",
                    Enums.FileType.TXT => "text/plain",
                    Enums.FileType.WORD => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                    Enums.FileType.EXCEL => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    _ => "application/octet-stream"
                };

                return File(document.Data, contentType, document.FileName);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
