using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NPaxAIChatAssistant.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddIsSensitiveToDocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSensitive",
                table: "Documents",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSensitive",
                table: "Documents");
        }
    }
}
