using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InpadStoreServer.Context.Migrations.PgSql.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MeasureUnit",
                table: "known_consumers",
                newName: "QuantityMeasureUnit");

            migrationBuilder.AddColumn<string>(
                name: "PowerMeasureUnit",
                table: "known_consumers",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CustomName",
                table: "consumers",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PowerMeasureUnit",
                table: "known_consumers");

            migrationBuilder.DropColumn(
                name: "CustomName",
                table: "consumers");

            migrationBuilder.RenameColumn(
                name: "QuantityMeasureUnit",
                table: "known_consumers",
                newName: "MeasureUnit");
        }
    }
}
