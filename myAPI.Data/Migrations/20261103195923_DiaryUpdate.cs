using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class DiaryUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Item",
                table: "DiaryEntries",
                newName: "Entry");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Entry",
                table: "DiaryEntries",
                newName: "Item");
        }
    }
}
