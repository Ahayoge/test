using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InpadStoreServer.Context.Migrations.PgSql.Migrations
{
    /// <inheritdoc />
    public partial class CustomConsumer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SubjectId",
                table: "known_consumers",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_known_consumers_SubjectId",
                table: "known_consumers",
                column: "SubjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_known_consumers_subjects_SubjectId",
                table: "known_consumers",
                column: "SubjectId",
                principalTable: "subjects",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_known_consumers_subjects_SubjectId",
                table: "known_consumers");

            migrationBuilder.DropIndex(
                name: "IX_known_consumers_SubjectId",
                table: "known_consumers");

            migrationBuilder.DropColumn(
                name: "SubjectId",
                table: "known_consumers");
        }
    }
}
