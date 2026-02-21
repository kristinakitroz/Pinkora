using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pinkora.Migrations
{
    /// <inheritdoc />
    public partial class RemoveImagePathFromProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Products");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Products",
                type: "nvarchar(260)",
                maxLength: 260,
                nullable: true);
        }
    }
}
