using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NPaxAIChatAssistant.Api.Migrations
{
    /// <inheritdoc />
    public partial class RefiningQueryLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InputTokenThroughput",
                table: "QueryLogs");

            migrationBuilder.RenameColumn(
                name: "TotalToolCalls",
                table: "QueryLogs",
                newName: "ReflectionTotalOutputToken");

            migrationBuilder.RenameColumn(
                name: "TotalOutputToken",
                table: "QueryLogs",
                newName: "ReflectionTotalInputToken");

            migrationBuilder.RenameColumn(
                name: "TotalInputToken",
                table: "QueryLogs",
                newName: "AnsweringTotalToolCalls");

            migrationBuilder.RenameColumn(
                name: "OverallThroughput",
                table: "QueryLogs",
                newName: "AnsweringTotalOutputToken");

            migrationBuilder.RenameColumn(
                name: "OutputTokenThroughput",
                table: "QueryLogs",
                newName: "AnsweringTotalInputToken");

            migrationBuilder.AddColumn<string>(
                name: "NodeStage",
                table: "QueryLogs",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ReflectionProviderId",
                table: "QueryLogs",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_QueryLogs_ReflectionProviderId",
                table: "QueryLogs",
                column: "ReflectionProviderId");

            migrationBuilder.AddForeignKey(
                name: "FK_QueryLogs_ServiceProviders_ReflectionProviderId",
                table: "QueryLogs",
                column: "ReflectionProviderId",
                principalTable: "ServiceProviders",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_QueryLogs_ServiceProviders_ReflectionProviderId",
                table: "QueryLogs");

            migrationBuilder.DropIndex(
                name: "IX_QueryLogs_ReflectionProviderId",
                table: "QueryLogs");

            migrationBuilder.DropColumn(
                name: "NodeStage",
                table: "QueryLogs");

            migrationBuilder.DropColumn(
                name: "ReflectionProviderId",
                table: "QueryLogs");

            migrationBuilder.RenameColumn(
                name: "ReflectionTotalOutputToken",
                table: "QueryLogs",
                newName: "TotalToolCalls");

            migrationBuilder.RenameColumn(
                name: "ReflectionTotalInputToken",
                table: "QueryLogs",
                newName: "TotalOutputToken");

            migrationBuilder.RenameColumn(
                name: "AnsweringTotalToolCalls",
                table: "QueryLogs",
                newName: "TotalInputToken");

            migrationBuilder.RenameColumn(
                name: "AnsweringTotalOutputToken",
                table: "QueryLogs",
                newName: "OverallThroughput");

            migrationBuilder.RenameColumn(
                name: "AnsweringTotalInputToken",
                table: "QueryLogs",
                newName: "OutputTokenThroughput");

            migrationBuilder.AddColumn<double>(
                name: "InputTokenThroughput",
                table: "QueryLogs",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
