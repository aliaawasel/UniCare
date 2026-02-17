using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UniCare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixxx : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomerAddressId",
                table: "MaintenanceRequests",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRequests_CustomerAddressId",
                table: "MaintenanceRequests",
                column: "CustomerAddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceRequests_CustomerAddresses_CustomerAddressId",
                table: "MaintenanceRequests",
                column: "CustomerAddressId",
                principalTable: "CustomerAddresses",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceRequests_CustomerAddresses_CustomerAddressId",
                table: "MaintenanceRequests");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceRequests_CustomerAddressId",
                table: "MaintenanceRequests");

            migrationBuilder.DropColumn(
                name: "CustomerAddressId",
                table: "MaintenanceRequests");
        }
    }
}
