using NPaxAIChatAssistant.Api.Dtos;

namespace NPaxAIChatAssistant.Api.Mapper.Custom
{
    public static class DocumentMapper
    {
        public static IEnumerable<GetDocumentResponse> ConvertToDto(this IEnumerable<EFModels.Document> data)
        {
            return data.Select(data => new GetDocumentResponse(
                DocumentId: data.DocumentId,
                FileName: data.FileName,
                ProductName: data.ProductName,
                DocumentType: data.DocumentType,
                Uploaded: data.Uploaded,
                DocumentTagsId: data.DocumentTagsId,
                IsSensitive: data.IsSensitive,
                OcrApplied: data.OcrApplied,
                ConversionMethod: data.ConversionMethod,
                VerificationStatus: data.VerificationStatus,
                VerificationLog: data.VerificationLog,
                PageCount: data.PageCount
            ));
        }
    }
}
