using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NPaxAIChatAssistant.Api.Migrations
{
    /// <inheritdoc />
    public partial class UniqueModelName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ProviderModelPricingMaster_ModelName",
                table: "ProviderModelPricingMaster",
                column: "ModelName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProviderModelPricingMaster_ModelName",
                table: "ProviderModelPricingMaster");
        }
    }
}
