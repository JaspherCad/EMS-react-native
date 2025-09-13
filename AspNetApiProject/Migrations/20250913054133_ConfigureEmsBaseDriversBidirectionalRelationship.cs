using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetApiProject.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureEmsBaseDriversBidirectionalRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_EmsBases_EmsBaseId",
                table: "AspNetUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_EmsBases_EmsBaseId",
                table: "AspNetUsers",
                column: "EmsBaseId",
                principalTable: "EmsBases",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_EmsBases_EmsBaseId",
                table: "AspNetUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_EmsBases_EmsBaseId",
                table: "AspNetUsers",
                column: "EmsBaseId",
                principalTable: "EmsBases",
                principalColumn: "Id");
        }
    }
}
