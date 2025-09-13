using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetApiProject.Migrations
{
    /// <inheritdoc />
    public partial class AddDriverToDispatch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "DriverCurrentLatitude",
                table: "Dispatches",
                type: "double precision",
                precision: 10,
                scale: 8,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "DriverCurrentLongitude",
                table: "Dispatches",
                type: "double precision",
                precision: 11,
                scale: 8,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DriverId",
                table: "Dispatches",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DriverLocationUpdatedAt",
                table: "Dispatches",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dispatches_DriverId",
                table: "Dispatches",
                column: "DriverId");

            migrationBuilder.AddForeignKey(
                name: "FK_Dispatches_AspNetUsers_DriverId",
                table: "Dispatches",
                column: "DriverId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dispatches_AspNetUsers_DriverId",
                table: "Dispatches");

            migrationBuilder.DropIndex(
                name: "IX_Dispatches_DriverId",
                table: "Dispatches");

            migrationBuilder.DropColumn(
                name: "DriverCurrentLatitude",
                table: "Dispatches");

            migrationBuilder.DropColumn(
                name: "DriverCurrentLongitude",
                table: "Dispatches");

            migrationBuilder.DropColumn(
                name: "DriverId",
                table: "Dispatches");

            migrationBuilder.DropColumn(
                name: "DriverLocationUpdatedAt",
                table: "Dispatches");
        }
    }
}
