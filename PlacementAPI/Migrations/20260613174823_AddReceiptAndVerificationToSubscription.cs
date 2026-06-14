using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlacementAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddReceiptAndVerificationToSubscription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Receipt",
                table: "Subscriptions",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Receipt",
                table: "Subscriptions");
        }
    }
}
