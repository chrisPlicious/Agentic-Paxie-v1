using System;
using System.Text.Json.Serialization;
using NPaxAIChatAssistant.Api.Enums;

namespace NPaxAIChatAssistant.Api.Dtos
{
    public sealed record DocumentRequest(
            string FileName, FileType DocumentType, string ProductName, int DocumentTagsId, byte[] Data, DateTime Uploaded, bool IsSensitive
        );

    public sealed record DocumentResponse(
        string Message, int Id
       );

    public sealed record GetDocumentResponse(
        int DocumentId,
        string FileName,
        string ProductName,
        FileType DocumentType,
        DateTime Uploaded,
        int DocumentTagsId,
        bool IsSensitive,
        bool OcrApplied,
        string ConversionMethod,
        string VerificationStatus,
        string? VerificationLog,
        int PageCount
    );

    public sealed record IngestionResultDto(
        [property: JsonPropertyName("status")]              string Status,
        [property: JsonPropertyName("conversion_method")]   string ConversionMethod,
        [property: JsonPropertyName("verification_status")] string VerificationStatus,
        [property: JsonPropertyName("reason")]              string? Reason,
        [property: JsonPropertyName("ocr_applied")]         bool OcrApplied
    );


}

