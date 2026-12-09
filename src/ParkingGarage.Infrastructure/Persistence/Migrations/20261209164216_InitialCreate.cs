using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingGarage.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "parking_stays",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    license_plate = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    entered_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    left_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    fee = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_parking_stays", x => x.id);
                    table.CheckConstraint("ck_parking_stays_left_after_entered", "left_at IS NULL OR left_at >= entered_at");
                });

            migrationBuilder.CreateIndex(
                name: "ux_parking_stays_open_license_plate",
                table: "parking_stays",
                column: "license_plate",
                unique: true,
                filter: "left_at IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "parking_stays");
        }
    }
}
