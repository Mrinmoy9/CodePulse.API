using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodePulse.API.Migrations
{
    /// <inheritdoc />
    public partial class Renamedproperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "URlHandle",
                table: "Categories",
                newName: "UrlHandle");

            migrationBuilder.RenameColumn(
                name: "PublishDate",
                table: "Blogposts",
                newName: "PublishedDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UrlHandle",
                table: "Categories",
                newName: "URlHandle");

            migrationBuilder.RenameColumn(
                name: "PublishedDate",
                table: "Blogposts",
                newName: "PublishDate");
        }
    }
}
