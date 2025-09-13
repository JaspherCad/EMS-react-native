using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetApiProject.Migrations
{
    /// <inheritdoc />
    public partial class AddedEmsBaseOnAppUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmsBaseId",
                table: "AspNetUsers",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_EmsBaseId",
                table: "AspNetUsers",
                column: "EmsBaseId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_EmsBases_EmsBaseId",
                table: "AspNetUsers",
                column: "EmsBaseId",
                principalTable: "EmsBases",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_EmsBases_EmsBaseId",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_EmsBaseId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "EmsBaseId",
                table: "AspNetUsers");
        }
    }
}
