using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InpadStoreServer.Context.Migrations.PgSql.Migrations
{
    /// <inheritdoc />
    public partial class RemoveInputsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_consumers_inputs_InputId",
                table: "consumers");

            migrationBuilder.DropTable(
                name: "inputs");

            migrationBuilder.RenameColumn(
                name: "InputId",
                table: "consumers",
                newName: "SectionId");

            migrationBuilder.RenameIndex(
                name: "IX_consumers_InputId",
                table: "consumers",
                newName: "IX_consumers_SectionId");

            migrationBuilder.AddForeignKey(
                name: "FK_consumers_sections_SectionId",
                table: "consumers",
                column: "SectionId",
                principalTable: "sections",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_consumers_sections_SectionId",
                table: "consumers");

            migrationBuilder.RenameColumn(
                name: "SectionId",
                table: "consumers",
                newName: "InputId");

            migrationBuilder.RenameIndex(
                name: "IX_consumers_SectionId",
                table: "consumers",
                newName: "IX_consumers_InputId");

            migrationBuilder.CreateTable(
                name: "inputs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SectionId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Name = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Uid = table.Column<Guid>(type: "uuid", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_inputs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_inputs_sections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "sections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_inputs_SectionId",
                table: "inputs",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_inputs_Uid",
                table: "inputs",
                column: "Uid",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_consumers_inputs_InputId",
                table: "consumers",
                column: "InputId",
                principalTable: "inputs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
