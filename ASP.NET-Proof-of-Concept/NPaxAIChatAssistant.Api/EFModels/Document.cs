using System;
using NPaxAIChatAssistant.Api.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace NPaxAIChatAssistant.Api.EFModels
{
    /// <summary>
    /// Document model representing a file stored in the database.
    /// </summary>
    public class Document
    {
        public int DocumentId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string? InterpretedContent { get; set; }
        public FileType DocumentType { get; set; }
        public byte[] Data { get; set; } = Array.Empty<byte>();
        public DateTime Uploaded { get; set; }
        public int DocumentTagsId { get; set; }
        public DocumentTags? DocumentTag { get; set; } 
        public bool IsSensitive { get; set; }
        public bool OcrApplied { get; set; }
        public string ConversionMethod { get; set; } = "native";
        public string VerificationStatus { get; set; } = "Pending";
        public string? VerificationLog { get; set; }
        public int PageCount { get; set; }
    }
}
