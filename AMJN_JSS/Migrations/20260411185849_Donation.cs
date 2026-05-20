using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AMJN_JSS.Migrations
{
    /// <inheritdoc />
    public partial class Donation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountNumber",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "BankName",
                table: "Donations");

            migrationBuilder.AddColumn<string>(
                name: "AccountNumber",
                table: "DonationRequests",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "DonationRequests",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "DonationRequests",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountNumber",
                table: "DonationRequests");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "DonationRequests");

            migrationBuilder.DropColumn(
                name: "BankName",
                table: "DonationRequests");

            migrationBuilder.AddColumn<string>(
                name: "AccountNumber",
                table: "Donations",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "Donations",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "BankName",
                table: "Donations",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
