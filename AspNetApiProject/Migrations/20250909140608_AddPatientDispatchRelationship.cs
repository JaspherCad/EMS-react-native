using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetApiProject.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientDispatchRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmsBaseId1",
                table: "Dispatches",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PatientId",
                table: "Dispatches",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dispatches_EmsBaseId1",
                table: "Dispatches",
                column: "EmsBaseId1");

            migrationBuilder.CreateIndex(
                name: "IX_Dispatches_PatientId",
                table: "Dispatches",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dispatches_EmsBases_EmsBaseId1",
                table: "Dispatches",
                column: "EmsBaseId1",
                principalTable: "EmsBases",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Dispatches_Patients_PatientId",
                table: "Dispatches",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dispatches_EmsBases_EmsBaseId1",
                table: "Dispatches");

            migrationBuilder.DropForeignKey(
                name: "FK_Dispatches_Patients_PatientId",
                table: "Dispatches");

            migrationBuilder.DropIndex(
                name: "IX_Dispatches_EmsBaseId1",
                table: "Dispatches");

            migrationBuilder.DropIndex(
                name: "IX_Dispatches_PatientId",
                table: "Dispatches");

            migrationBuilder.DropColumn(
                name: "EmsBaseId1",
                table: "Dispatches");

            migrationBuilder.DropColumn(
                name: "PatientId",
                table: "Dispatches");
        }
    }
}
