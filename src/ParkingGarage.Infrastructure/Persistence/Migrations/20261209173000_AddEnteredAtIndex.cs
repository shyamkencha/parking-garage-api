using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingGarage.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEnteredAtIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_parking_stays_entered_at",
                table: "parking_stays",
                column: "entered_at");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_parking_stays_entered_at",
                table: "parking_stays");
        }
    }
}
