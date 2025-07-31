using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class Updatetables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentSchedules");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseDetails",
                table: "CourseDetails");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "AspNetUsers",
                newName: "SecondName");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "AspNetUsers",
                newName: "ThirdName");

            migrationBuilder.AlterColumn<string>(
                name: "Phone_Number",
                table: "Students",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "Class_number",
                table: "ScheduleTeacherCourses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "School_ClassId",
                table: "CourseDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Cartoon_video",
                table: "CourseDetails",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Governorate",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseDetails",
                table: "CourseDetails",
                columns: new[] { "CourseId", "Lecture", "School_ClassId" });

            migrationBuilder.CreateTable(
                name: "studentAttendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPresent = table.Column<bool>(type: "bit", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    scheduleTeacherCourseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_studentAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_studentAttendances_ScheduleTeacherCourses_scheduleTeacherCourseId",
                        column: x => x.scheduleTeacherCourseId,
                        principalTable: "ScheduleTeacherCourses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_studentAttendances_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6dc6528a-b280-4770-9eae-82671ee81ef7",
                columns: new[] { "Country", "FirstName", "Governorate", "SecondName" },
                values: new object[] { null, "Admin", null, "Platform" });

            migrationBuilder.CreateIndex(
                name: "IX_CourseDetails_School_ClassId",
                table: "CourseDetails",
                column: "School_ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_studentAttendances_scheduleTeacherCourseId",
                table: "studentAttendances",
                column: "scheduleTeacherCourseId");

            migrationBuilder.CreateIndex(
                name: "IX_studentAttendances_StudentId",
                table: "studentAttendances",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseDetails_school_Classes_School_ClassId",
                table: "CourseDetails",
                column: "School_ClassId",
                principalTable: "school_Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseDetails_school_Classes_School_ClassId",
                table: "CourseDetails");

            migrationBuilder.DropTable(
                name: "studentAttendances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CourseDetails",
                table: "CourseDetails");

            migrationBuilder.DropIndex(
                name: "IX_CourseDetails_School_ClassId",
                table: "CourseDetails");

            migrationBuilder.DropColumn(
                name: "Class_number",
                table: "ScheduleTeacherCourses");

            migrationBuilder.DropColumn(
                name: "School_ClassId",
                table: "CourseDetails");

            migrationBuilder.DropColumn(
                name: "Cartoon_video",
                table: "CourseDetails");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Governorate",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ThirdName",
                table: "AspNetUsers",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "SecondName",
                table: "AspNetUsers",
                newName: "Name");

            migrationBuilder.AlterColumn<string>(
                name: "Phone_Number",
                table: "Students",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CourseDetails",
                table: "CourseDetails",
                columns: new[] { "CourseId", "Lecture" });

            migrationBuilder.CreateTable(
                name: "StudentSchedules",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ScheduleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentSchedules", x => new { x.StudentId, x.ScheduleId });
                    table.ForeignKey(
                        name: "FK_StudentSchedules_AcademicSchedules_ScheduleId",
                        column: x => x.ScheduleId,
                        principalTable: "AcademicSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentSchedules_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6dc6528a-b280-4770-9eae-82671ee81ef7",
                column: "Name",
                value: "Admin");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSchedules_ScheduleId",
                table: "StudentSchedules",
                column: "ScheduleId");
        }
    }
}
