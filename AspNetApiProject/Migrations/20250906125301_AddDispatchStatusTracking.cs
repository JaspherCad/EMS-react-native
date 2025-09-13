using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspNetApiProject.Migrations
{
    /// <inheritdoc />
    public partial class AddDispatchStatusTracking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Dispatches",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "StatusUpdatedAt",
                table: "Dispatches",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StatusUpdatedBy",
                table: "Dispatches",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Dispatches");

            migrationBuilder.DropColumn(
                name: "StatusUpdatedAt",
                table: "Dispatches");

            migrationBuilder.DropColumn(
                name: "StatusUpdatedBy",
                table: "Dispatches");
        }
    }
}
