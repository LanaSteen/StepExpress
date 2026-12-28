using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StepExpress.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class photoAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PhotoUrl",
                table: "Drivers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PhotoUrl",
                table: "Drivers");
        }
    }
}
