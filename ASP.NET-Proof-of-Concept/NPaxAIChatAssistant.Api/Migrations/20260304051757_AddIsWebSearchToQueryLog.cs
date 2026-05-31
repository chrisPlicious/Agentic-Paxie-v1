using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NPaxAIChatAssistant.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddIsWebSearchToQueryLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsWebSearch",
                table: "QueryLogs",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsWebSearch",
                table: "QueryLogs");
        }
    }
}
