using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AMJN_JSS.Migrations
{
    /// <inheritdoc />
    public partial class AccName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountName",
                table: "DonationRequests",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountName",
                table: "DonationRequests");
        }
    }
}
