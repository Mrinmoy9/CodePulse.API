using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodePulse.API.Migrations.AuthDb
{
    /// <inheritdoc />
    public partial class UpdateAdminPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "84e6c991-715b-47e8-8152-bd5a87bd5a60",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKD232U2wdPGYjj4aftm7BNUM7YU3cVEHuX1ECfJomLvqQGFdf27aj5MImOai2vV2w==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "84e6c991-715b-47e8-8152-bd5a87bd5a60",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENS+viGVN1xv/+uBYSb0RbGepWQ+zGd4x71UheBjEHS9TpI96eGB7CARbyCzSe0Kbg==");
        }
    }
}
