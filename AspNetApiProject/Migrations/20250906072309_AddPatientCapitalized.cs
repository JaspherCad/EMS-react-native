using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetApiProject.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientCapitalized : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "severity",
                table: "Patients",
                newName: "Severity");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Patients",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "longitude",
                table: "Patients",
                newName: "Longitude");

            migrationBuilder.RenameColumn(
                name: "latitude",
                table: "Patients",
                newName: "Latitude");

            migrationBuilder.RenameColumn(
                name: "gender",
                table: "Patients",
                newName: "Gender");

            migrationBuilder.RenameColumn(
                name: "condition",
                table: "Patients",
                newName: "Condition");

            migrationBuilder.RenameColumn(
                name: "age",
                table: "Patients",
                newName: "Age");

            migrationBuilder.RenameColumn(
                name: "address",
                table: "Patients",
                newName: "Address");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Severity",
                table: "Patients",
                newName: "severity");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Patients",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Longitude",
                table: "Patients",
                newName: "longitude");

            migrationBuilder.RenameColumn(
                name: "Latitude",
                table: "Patients",
                newName: "latitude");

            migrationBuilder.RenameColumn(
                name: "Gender",
                table: "Patients",
                newName: "gender");

            migrationBuilder.RenameColumn(
                name: "Condition",
                table: "Patients",
                newName: "condition");

            migrationBuilder.RenameColumn(
                name: "Age",
                table: "Patients",
                newName: "age");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Patients",
                newName: "address");
        }
    }
}
