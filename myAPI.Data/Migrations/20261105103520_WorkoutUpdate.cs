using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace myAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class WorkoutUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Variant",
                table: "WorkoutRoutines");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Variant",
                table: "WorkoutRoutines",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
