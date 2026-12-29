using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocationVoitures.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjoutPrix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PrixJournalier",
                table: "Vehicules",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PrixJournalier",
                table: "Vehicules");
        }
    }
}
