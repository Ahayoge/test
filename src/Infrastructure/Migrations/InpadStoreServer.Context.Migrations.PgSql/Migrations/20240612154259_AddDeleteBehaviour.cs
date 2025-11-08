using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InpadStoreServer.Context.Migrations.PgSql.Migrations
{
    /// <inheritdoc />
    public partial class AddDeleteBehaviour : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_consumers_inputs_InputId",
                table: "consumers");

            migrationBuilder.AddForeignKey(
                name: "FK_consumers_inputs_InputId",
                table: "consumers",
                column: "InputId",
                principalTable: "inputs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_consumers_inputs_InputId",
                table: "consumers");

            migrationBuilder.AddForeignKey(
                name: "FK_consumers_inputs_InputId",
                table: "consumers",
                column: "InputId",
                principalTable: "inputs",
                principalColumn: "Id");
        }
    }
}
