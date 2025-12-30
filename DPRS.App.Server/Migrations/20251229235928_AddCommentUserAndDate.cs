using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DPRS.App.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddCommentUserAndDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Content",
                table: "Comments",
                newName: "Username");

            migrationBuilder.RenameColumn(
                name: "Author",
                table: "Comments",
                newName: "Text");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Username",
                table: "Comments",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "Text",
                table: "Comments",
                newName: "Author");
        }
    }
}
