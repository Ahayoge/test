using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InpadStoreServer.Context.Migrations.PgSql.Migrations
{
    /// <inheritdoc />
    public partial class AddWarmConsumers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "heat_consumers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Floors = table.Column<int>(type: "integer", nullable: false),
                    T = table.Column<int>(type: "integer", nullable: false),
                    Area = table.Column<double>(type: "double precision", nullable: false),
                    Bathrooms = table.Column<int>(type: "integer", nullable: false),
                    QkW = table.Column<double>(type: "double precision", nullable: false),
                    QGcal = table.Column<double>(type: "double precision", nullable: false),
                    WarmSectionId = table.Column<int>(type: "integer", nullable: false),
                    Uid = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_heat_consumers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_heat_consumers_warm_section_WarmSectionId",
                        column: x => x.WarmSectionId,
                        principalTable: "warm_section",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "hot_water_supply_consumers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Th = table.Column<int>(type: "integer", nullable: false),
                    Tc = table.Column<int>(type: "integer", nullable: false),
                    QHour = table.Column<double>(type: "double precision", nullable: false),
                    QkW = table.Column<double>(type: "double precision", nullable: false),
                    QGcal = table.Column<double>(type: "double precision", nullable: false),
                    QkWWithReserve = table.Column<double>(type: "double precision", nullable: false),
                    QGcalWithReserve = table.Column<double>(type: "double precision", nullable: false),
                    WarmSectionId = table.Column<int>(type: "integer", nullable: false),
                    Uid = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_hot_water_supply_consumers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_hot_water_supply_consumers_warm_section_WarmSectionId",
                        column: x => x.WarmSectionId,
                        principalTable: "warm_section",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ventilation_consumers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    To = table.Column<int>(type: "integer", nullable: false),
                    Ti = table.Column<int>(type: "integer", nullable: false),
                    Q = table.Column<double>(type: "double precision", nullable: false),
                    QkW = table.Column<double>(type: "double precision", nullable: false),
                    QGcal = table.Column<double>(type: "double precision", nullable: false),
                    WarmSectionId = table.Column<int>(type: "integer", nullable: false),
                    Uid = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ventilation_consumers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ventilation_consumers_warm_section_WarmSectionId",
                        column: x => x.WarmSectionId,
                        principalTable: "warm_section",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_heat_consumers_Uid",
                table: "heat_consumers",
                column: "Uid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_heat_consumers_WarmSectionId",
                table: "heat_consumers",
                column: "WarmSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_hot_water_supply_consumers_Uid",
                table: "hot_water_supply_consumers",
                column: "Uid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_hot_water_supply_consumers_WarmSectionId",
                table: "hot_water_supply_consumers",
                column: "WarmSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_ventilation_consumers_Uid",
                table: "ventilation_consumers",
                column: "Uid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ventilation_consumers_WarmSectionId",
                table: "ventilation_consumers",
                column: "WarmSectionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "heat_consumers");

            migrationBuilder.DropTable(
                name: "hot_water_supply_consumers");

            migrationBuilder.DropTable(
                name: "ventilation_consumers");
        }
    }
}
