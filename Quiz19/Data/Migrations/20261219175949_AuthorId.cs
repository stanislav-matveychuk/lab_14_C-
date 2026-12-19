using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quiz19.Data.Migrations
{
    /// <inheritdoc />
    public partial class AuthorId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "OwnerId",
                table: "Quiztasks",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OwnerId",
                table: "Quiztasks");
        }
    }
}
