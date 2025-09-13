using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AspNetApiProject.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedDataToMatchFastAPI : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "EmsBases",
                columns: new[] { "Id", "BaseName", "LastAvailableTime", "Latitude", "Longitude", "Status" },
                values: new object[,]
                {
                    { 163, "163 Base - Barangay Hall IVC", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 14.6270218, 121.0797032, "Available" },
                    { 164, "164 Base - DRRMO Building, Barangay Fortune", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 14.662868899999999, 121.12142350000001, "Available" },
                    { 165, "165 Base - St. Benedict Barangay Nangka", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 14.673727400000001, 121.108795, "Available" },
                    { 166, "166 Base - CHO Office, Barangay Sto.niño", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 14.6399746, 121.0965973, "Available" },
                    { 167, "167 Base - Barangay Hall Kalumpang", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 14.624179, 121.0933239, "Available" },
                    { 169, "169 Base - Pugad Lawin, Barangay Fortune", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 14.658430600000001, 121.13120480000001, "Available" }
                });

            migrationBuilder.InsertData(
                table: "Hospitals",
                columns: new[] { "Id", "HasER", "HospitalName", "Latitude", "Level", "Longitude" },
                values: new object[,]
                {
                    { 1, true, "Amang Rodriguez Memorial Medical Center", 14.6361025, "3", 121.0984445 },
                    { 2, true, "Garcia General Hospital", 14.6512201, "1", 121.1109386 },
                    { 3, true, "Saint Anthony Medical Center", 14.6245013, "3", 121.1027964 },
                    { 4, true, "SDS Medical Center", 14.6394264, "1", 121.1101051 },
                    { 5, true, "Saint Victoria Hospital", 14.6421814, "1", 121.094689 },
                    { 6, true, "St. Vincent Hospital", 14.650953700000001, "1", 121.1076272 },
                    { 7, true, "VT Maternity Hospital", 14.6371064, "1", 121.09944 },
                    { 8, true, "Marikina Doctors Hospital and Medical Center", 14.6210693, "3", 121.0825904 },
                    { 9, true, "Marikina Valley Medical Center", 14.6348962, "3", 121.1041207 },
                    { 10, true, "P. Gonzales Memorial Hospital", 14.649127500000001, "1", 121.0984563 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EmsBases",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "EmsBases",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "EmsBases",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "EmsBases",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "EmsBases",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "EmsBases",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Hospitals",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
