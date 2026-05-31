using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NPaxAIChatAssistant.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixedRelationshipandField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ProviderModelPricingMaster",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ModelName",
                table: "ProviderModelPricingMaster",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "EmbeddingProviderId",
                table: "EmbeddingLogs",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "LLMProviderId",
                table: "EmbeddingLogs",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_EmbeddingLogs_EmbeddingProviderId",
                table: "EmbeddingLogs",
                column: "EmbeddingProviderId");

            migrationBuilder.CreateIndex(
                name: "IX_EmbeddingLogs_LLMProviderId",
                table: "EmbeddingLogs",
                column: "LLMProviderId");

            migrationBuilder.AddForeignKey(
                name: "FK_EmbeddingLogs_ServiceProviders_EmbeddingProviderId",
                table: "EmbeddingLogs",
                column: "EmbeddingProviderId",
                principalTable: "ServiceProviders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmbeddingLogs_ServiceProviders_LLMProviderId",
                table: "EmbeddingLogs",
                column: "LLMProviderId",
                principalTable: "ServiceProviders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmbeddingLogs_ServiceProviders_EmbeddingProviderId",
                table: "EmbeddingLogs");

            migrationBuilder.DropForeignKey(
                name: "FK_EmbeddingLogs_ServiceProviders_LLMProviderId",
                table: "EmbeddingLogs");

            migrationBuilder.DropIndex(
                name: "IX_EmbeddingLogs_EmbeddingProviderId",
                table: "EmbeddingLogs");

            migrationBuilder.DropIndex(
                name: "IX_EmbeddingLogs_LLMProviderId",
                table: "EmbeddingLogs");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ProviderModelPricingMaster");

            migrationBuilder.DropColumn(
                name: "ModelName",
                table: "ProviderModelPricingMaster");

            migrationBuilder.DropColumn(
                name: "EmbeddingProviderId",
                table: "EmbeddingLogs");

            migrationBuilder.DropColumn(
                name: "LLMProviderId",
                table: "EmbeddingLogs");
        }
    }
}
