using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class CreateSchaduleTime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ScheduleTimeId",
                table: "Students",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScheduleTimeId",
                table: "AcademicSchedules",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ScheduleTime",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScheduleTime", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "ScheduleTime",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "صباحي" },
                    { 2, "مسائي" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_ScheduleTimeId",
                table: "Students",
                column: "ScheduleTimeId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSchedules_ScheduleTimeId",
                table: "AcademicSchedules",
                column: "ScheduleTimeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicSchedules_ScheduleTime_ScheduleTimeId",
                table: "AcademicSchedules",
                column: "ScheduleTimeId",
                principalTable: "ScheduleTime",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_ScheduleTime_ScheduleTimeId",
                table: "Students",
                column: "ScheduleTimeId",
                principalTable: "ScheduleTime",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSchedules_ScheduleTime_ScheduleTimeId",
                table: "AcademicSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_ScheduleTime_ScheduleTimeId",
                table: "Students");

            migrationBuilder.DropTable(
                name: "ScheduleTime");

            migrationBuilder.DropIndex(
                name: "IX_Students_ScheduleTimeId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_AcademicSchedules_ScheduleTimeId",
                table: "AcademicSchedules");

            migrationBuilder.DropColumn(
                name: "ScheduleTimeId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "ScheduleTimeId",
                table: "AcademicSchedules");
        }
    }
}
