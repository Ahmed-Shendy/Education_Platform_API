using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class Updateschedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSchedules_Semesters_SemesterId",
                table: "AcademicSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSchedules_school_Classes_School_ClassId",
                table: "AcademicSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleTeacherCourses_AcademicSchedules_ScheduleId",
                table: "ScheduleTeacherCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleTeacherCourses_Courses_CourseId",
                table: "ScheduleTeacherCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleTeacherCourses_Teachers_TeacherId",
                table: "ScheduleTeacherCourses");

            migrationBuilder.DropIndex(
                name: "IX_AcademicSchedules_School_ClassId",
                table: "AcademicSchedules");

            migrationBuilder.DropColumn(
                name: "Date",
                table: "AcademicSchedules");

            migrationBuilder.DropColumn(
                name: "School_ClassId",
                table: "AcademicSchedules");

            migrationBuilder.RenameColumn(
                name: "ScheduleId",
                table: "ScheduleTeacherCourses",
                newName: "ScheduleDayesId");

            migrationBuilder.RenameIndex(
                name: "IX_ScheduleTeacherCourses_ScheduleId",
                table: "ScheduleTeacherCourses",
                newName: "IX_ScheduleTeacherCourses_ScheduleDayesId");

            migrationBuilder.AlterColumn<int>(
                name: "TeacherId",
                table: "ScheduleTeacherCourses",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "AcademicYearId",
                table: "AcademicSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StudyLevelId",
                table: "AcademicSchedules",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "scheduleDayes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcademicScheduleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_scheduleDayes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_scheduleDayes_AcademicSchedules_AcademicScheduleId",
                        column: x => x.AcademicScheduleId,
                        principalTable: "AcademicSchedules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSchedules_AcademicYearId",
                table: "AcademicSchedules",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSchedules_StudyLevelId",
                table: "AcademicSchedules",
                column: "StudyLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_scheduleDayes_AcademicScheduleId",
                table: "scheduleDayes",
                column: "AcademicScheduleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicSchedules_AcademicYears_AcademicYearId",
                table: "AcademicSchedules",
                column: "AcademicYearId",
                principalTable: "AcademicYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicSchedules_Semesters_SemesterId",
                table: "AcademicSchedules",
                column: "SemesterId",
                principalTable: "Semesters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicSchedules_StudyLevels_StudyLevelId",
                table: "AcademicSchedules",
                column: "StudyLevelId",
                principalTable: "StudyLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleTeacherCourses_Courses_CourseId",
                table: "ScheduleTeacherCourses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleTeacherCourses_Teachers_TeacherId",
                table: "ScheduleTeacherCourses",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleTeacherCourses_scheduleDayes_ScheduleDayesId",
                table: "ScheduleTeacherCourses",
                column: "ScheduleDayesId",
                principalTable: "scheduleDayes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSchedules_AcademicYears_AcademicYearId",
                table: "AcademicSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSchedules_Semesters_SemesterId",
                table: "AcademicSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_AcademicSchedules_StudyLevels_StudyLevelId",
                table: "AcademicSchedules");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleTeacherCourses_Courses_CourseId",
                table: "ScheduleTeacherCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleTeacherCourses_Teachers_TeacherId",
                table: "ScheduleTeacherCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_ScheduleTeacherCourses_scheduleDayes_ScheduleDayesId",
                table: "ScheduleTeacherCourses");

            migrationBuilder.DropTable(
                name: "scheduleDayes");

            migrationBuilder.DropIndex(
                name: "IX_AcademicSchedules_AcademicYearId",
                table: "AcademicSchedules");

            migrationBuilder.DropIndex(
                name: "IX_AcademicSchedules_StudyLevelId",
                table: "AcademicSchedules");

            migrationBuilder.DropColumn(
                name: "AcademicYearId",
                table: "AcademicSchedules");

            migrationBuilder.DropColumn(
                name: "StudyLevelId",
                table: "AcademicSchedules");

            migrationBuilder.RenameColumn(
                name: "ScheduleDayesId",
                table: "ScheduleTeacherCourses",
                newName: "ScheduleId");

            migrationBuilder.RenameIndex(
                name: "IX_ScheduleTeacherCourses_ScheduleDayesId",
                table: "ScheduleTeacherCourses",
                newName: "IX_ScheduleTeacherCourses_ScheduleId");

            migrationBuilder.AlterColumn<int>(
                name: "TeacherId",
                table: "ScheduleTeacherCourses",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "Date",
                table: "AcademicSchedules",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "School_ClassId",
                table: "AcademicSchedules",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AcademicSchedules_School_ClassId",
                table: "AcademicSchedules",
                column: "School_ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicSchedules_Semesters_SemesterId",
                table: "AcademicSchedules",
                column: "SemesterId",
                principalTable: "Semesters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AcademicSchedules_school_Classes_School_ClassId",
                table: "AcademicSchedules",
                column: "School_ClassId",
                principalTable: "school_Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleTeacherCourses_AcademicSchedules_ScheduleId",
                table: "ScheduleTeacherCourses",
                column: "ScheduleId",
                principalTable: "AcademicSchedules",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleTeacherCourses_Courses_CourseId",
                table: "ScheduleTeacherCourses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ScheduleTeacherCourses_Teachers_TeacherId",
                table: "ScheduleTeacherCourses",
                column: "TeacherId",
                principalTable: "Teachers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
