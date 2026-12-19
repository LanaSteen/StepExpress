using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StepExpress.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class driverUserIdAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Drivers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Drivers_ApplicationUserId",
                table: "Drivers",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Drivers_AspNetUsers_ApplicationUserId",
                table: "Drivers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Drivers_AspNetUsers_ApplicationUserId",
                table: "Drivers");

            migrationBuilder.DropIndex(
                name: "IX_Drivers_ApplicationUserId",
                table: "Drivers");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Drivers");
        }
    }
}
