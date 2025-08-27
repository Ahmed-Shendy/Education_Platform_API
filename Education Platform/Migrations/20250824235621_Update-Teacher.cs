using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTeacher : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Teachers_Stages_StageId",
                table: "Teachers");

            migrationBuilder.DropIndex(
                name: "IX_Teachers_StageId",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "StageId",
                table: "Teachers");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeleteTime",
                table: "Teachers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Teachers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeleteTime",
                table: "Teachers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Teachers");

            migrationBuilder.AddColumn<int>(
                name: "StageId",
                table: "Teachers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Teachers_StageId",
                table: "Teachers",
                column: "StageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Teachers_Stages_StageId",
                table: "Teachers",
                column: "StageId",
                principalTable: "Stages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
