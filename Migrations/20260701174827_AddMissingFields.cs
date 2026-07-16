using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SafetyManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AircraftTypeOther",
                table: "HazardReports",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "HazardTypeOther",
                table: "HazardReports",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationOther",
                table: "HazardReports",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhaseOfFlightOther",
                table: "HazardReports",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AircraftTypeOther",
                table: "HazardReports");

            migrationBuilder.DropColumn(
                name: "HazardTypeOther",
                table: "HazardReports");

            migrationBuilder.DropColumn(
                name: "LocationOther",
                table: "HazardReports");

            migrationBuilder.DropColumn(
                name: "PhaseOfFlightOther",
                table: "HazardReports");
        }
    }
}
