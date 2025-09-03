using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class CreateSchaduleTime2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSchedules_ScheduleTime_ScheduleTimeId",
                table: "AcademicSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_ScheduleTime_ScheduleTimeId",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ScheduleTime",
                table: "ScheduleTime");

            migrationBuilder.RenameTable(
                name: "ScheduleTime",
                newName: "ScheduleTimes");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScheduleTimes",
                table: "ScheduleTimes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicSchedules_ScheduleTimes_ScheduleTimeId",
                table: "AcademicSchedules",
                column: "ScheduleTimeId",
                principalTable: "ScheduleTimes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Students_ScheduleTimes_ScheduleTimeId",
                table: "Students",
                column: "ScheduleTimeId",
                principalTable: "ScheduleTimes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSchedules_ScheduleTimes_ScheduleTimeId",
                table: "AcademicSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_Students_ScheduleTimes_ScheduleTimeId",
                table: "Students");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ScheduleTimes",
                table: "ScheduleTimes");

            migrationBuilder.RenameTable(
                name: "ScheduleTimes",
                newName: "ScheduleTime");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ScheduleTime",
                table: "ScheduleTime",
                column: "Id");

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
    }
}
