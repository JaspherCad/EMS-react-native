using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AspNetApiProject.Migrations
{
    /// <inheritdoc />
    public partial class AddEmsModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EmsBases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BaseName = table.Column<string>(type: "text", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", precision: 10, scale: 8, nullable: false),
                    Longitude = table.Column<double>(type: "double precision", precision: 11, scale: 8, nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false),
                    LastAvailableTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmsBases", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hospitals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HospitalName = table.Column<string>(type: "text", nullable: false),
                    Level = table.Column<string>(type: "text", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", precision: 10, scale: 8, nullable: false),
                    Longitude = table.Column<double>(type: "double precision", precision: 11, scale: 8, nullable: false),
                    HasER = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hospitals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dispatches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WhoDispatchedId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreationTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    HospitalId = table.Column<int>(type: "integer", nullable: false),
                    EmsBaseId = table.Column<int>(type: "integer", nullable: false),
                    EmergencyLatitude = table.Column<double>(type: "double precision", precision: 10, scale: 8, nullable: false),
                    EmergencyLongitude = table.Column<double>(type: "double precision", precision: 11, scale: 8, nullable: false),
                    Severity = table.Column<string>(type: "text", nullable: false),
                    Condition = table.Column<string>(type: "text", nullable: false),
                    DistanceToHospitalKm = table.Column<double>(type: "double precision", precision: 8, scale: 3, nullable: true),
                    DistanceToEmsBaseKm = table.Column<double>(type: "double precision", precision: 8, scale: 3, nullable: true),
                    EstimatedTotalTimeMin = table.Column<double>(type: "double precision", precision: 8, scale: 2, nullable: true),
                    IsFallbackCalculation = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dispatches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dispatches_AspNetUsers_WhoDispatchedId",
                        column: x => x.WhoDispatchedId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Dispatches_EmsBases_EmsBaseId",
                        column: x => x.EmsBaseId,
                        principalTable: "EmsBases",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Dispatches_Hospitals_HospitalId",
                        column: x => x.HospitalId,
                        principalTable: "Hospitals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dispatches_EmsBaseId",
                table: "Dispatches",
                column: "EmsBaseId");

            migrationBuilder.CreateIndex(
                name: "IX_Dispatches_HospitalId",
                table: "Dispatches",
                column: "HospitalId");

            migrationBuilder.CreateIndex(
                name: "IX_Dispatches_WhoDispatchedId",
                table: "Dispatches",
                column: "WhoDispatchedId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Dispatches");

            migrationBuilder.DropTable(
                name: "EmsBases");

            migrationBuilder.DropTable(
                name: "Hospitals");
        }
    }
}
