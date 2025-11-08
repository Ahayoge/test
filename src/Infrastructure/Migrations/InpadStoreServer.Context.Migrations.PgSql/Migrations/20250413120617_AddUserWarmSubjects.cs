using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InpadStoreServer.Context.Migrations.PgSql.Migrations
{
    /// <inheritdoc />
    public partial class AddUserWarmSubjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "warm_subjects",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_warm_subjects_UserId",
                table: "warm_subjects",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_warm_subjects_users_UserId",
                table: "warm_subjects",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_warm_subjects_users_UserId",
                table: "warm_subjects");

            migrationBuilder.DropIndex(
                name: "IX_warm_subjects_UserId",
                table: "warm_subjects");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "warm_subjects");
        }
    }
}
