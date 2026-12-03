using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ErpsoftwareTution.Migrations
{
    /// <inheritdoc />
    public partial class ChangeCityToTextfdgdf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Active",
                table: "StudentEnrollments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Active",
                table: "StudentEnrollments");
        }
    }
}
