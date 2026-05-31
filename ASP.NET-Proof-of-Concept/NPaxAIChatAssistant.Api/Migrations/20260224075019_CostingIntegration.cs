using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NPaxAIChatAssistant.Api.Migrations
{
    /// <inheritdoc />
    public partial class CostingIntegration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmbeddingLogsId",
                table: "ServiceProviders",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmbeddingLogsId1",
                table: "ServiceProviders",
                type: "integer",
                nullable: true);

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
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "LLMProviderId",
                table: "EmbeddingLogs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviders_EmbeddingLogsId",
                table: "ServiceProviders",
                column: "EmbeddingLogsId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceProviders_EmbeddingLogsId1",
                table: "ServiceProviders",
                column: "EmbeddingLogsId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceProviders_EmbeddingLogs_EmbeddingLogsId",
                table: "ServiceProviders",
                column: "EmbeddingLogsId",
                principalTable: "EmbeddingLogs",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceProviders_EmbeddingLogs_EmbeddingLogsId1",
                table: "ServiceProviders",
                column: "EmbeddingLogsId1",
                principalTable: "EmbeddingLogs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceProviders_EmbeddingLogs_EmbeddingLogsId",
                table: "ServiceProviders");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceProviders_EmbeddingLogs_EmbeddingLogsId1",
                table: "ServiceProviders");

            migrationBuilder.DropIndex(
                name: "IX_ServiceProviders_EmbeddingLogsId",
                table: "ServiceProviders");

            migrationBuilder.DropIndex(
                name: "IX_ServiceProviders_EmbeddingLogsId1",
                table: "ServiceProviders");

            migrationBuilder.DropColumn(
                name: "EmbeddingLogsId",
                table: "ServiceProviders");

            migrationBuilder.DropColumn(
                name: "EmbeddingLogsId1",
                table: "ServiceProviders");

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
