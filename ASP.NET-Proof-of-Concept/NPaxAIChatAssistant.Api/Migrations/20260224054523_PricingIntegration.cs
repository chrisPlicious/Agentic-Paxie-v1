using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace NPaxAIChatAssistant.Api.Migrations
{
    /// <inheritdoc />
    public partial class PricingIntegration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProviderModelPricingMaster",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    InputPricePerMillionToken = table.Column<double>(type: "double precision", nullable: false),
                    CachedInputPricePerMillionToken = table.Column<double>(type: "double precision", nullable: false),
                    OutputPricePerMillionToken = table.Column<double>(type: "double precision", nullable: false),
                    ServiceProviderId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProviderModelPricingMaster", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProviderModelPricingMaster_ServiceProviders_ServiceProvider~",
                        column: x => x.ServiceProviderId,
                        principalTable: "ServiceProviders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ProviderModelPricingMaster_ServiceProviderId",
                table: "ProviderModelPricingMaster",
                column: "ServiceProviderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ProviderModelPricingMaster");
        }
    }
}
