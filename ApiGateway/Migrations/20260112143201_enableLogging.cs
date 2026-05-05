using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiGateway.Migrations
{
    /// <inheritdoc />
    public partial class enableLogging : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ApiRouteConfig_RouteId",
                table: "ApiRouteConfig");

            migrationBuilder.AddColumn<bool>(
                name: "EnableLog",
                table: "ApiRouteConfig",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_ApiRouteConfig_RouteId",
                table: "ApiRouteConfig",
                column: "RouteId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ApiRouteConfig_RouteId",
                table: "ApiRouteConfig");

            migrationBuilder.DropColumn(
                name: "EnableLog",
                table: "ApiRouteConfig");

            migrationBuilder.CreateIndex(
                name: "IX_ApiRouteConfig_RouteId",
                table: "ApiRouteConfig",
                column: "RouteId");
        }
    }
}
