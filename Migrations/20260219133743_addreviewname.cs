using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pinkora.Migrations
{
    /// <inheritdoc />
    public partial class addreviewname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "ProductReviews",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAnonymous",
                table: "ProductReviews",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "ProductReviews");

            migrationBuilder.DropColumn(
                name: "IsAnonymous",
                table: "ProductReviews");
        }
    }
}
