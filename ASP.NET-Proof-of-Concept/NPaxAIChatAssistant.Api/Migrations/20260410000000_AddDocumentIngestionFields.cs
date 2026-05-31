using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NPaxAIChatAssistant.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentIngestionFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Documents — ingestion pipeline fields
            migrationBuilder.AddColumn<bool>(
                name: "OcrApplied",
                table: "Documents",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ConversionMethod",
                table: "Documents",
                type: "text",
                nullable: false,
                defaultValue: "native");

            migrationBuilder.AddColumn<string>(
                name: "VerificationStatus",
                table: "Documents",
                type: "text",
                nullable: false,
                defaultValue: "Pending");

            migrationBuilder.AddColumn<string>(
                name: "VerificationLog",
                table: "Documents",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PageCount",
                table: "Documents",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // EmbeddingLogs — ingestion observability fields
            migrationBuilder.AddColumn<bool>(
                name: "OcrApplied",
                table: "EmbeddingLogs",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ConversionMethod",
                table: "EmbeddingLogs",
                type: "text",
                nullable: false,
                defaultValue: "native");

            migrationBuilder.AddColumn<string>(
                name: "VerificationStatus",
                table: "EmbeddingLogs",
                type: "text",
                nullable: false,
                defaultValue: "Pending");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "OcrApplied",          table: "Documents");
            migrationBuilder.DropColumn(name: "ConversionMethod",    table: "Documents");
            migrationBuilder.DropColumn(name: "VerificationStatus",  table: "Documents");
            migrationBuilder.DropColumn(name: "VerificationLog",     table: "Documents");
            migrationBuilder.DropColumn(name: "PageCount",           table: "Documents");

            migrationBuilder.DropColumn(name: "OcrApplied",          table: "EmbeddingLogs");
            migrationBuilder.DropColumn(name: "ConversionMethod",    table: "EmbeddingLogs");
            migrationBuilder.DropColumn(name: "VerificationStatus",  table: "EmbeddingLogs");
        }
    }
}
