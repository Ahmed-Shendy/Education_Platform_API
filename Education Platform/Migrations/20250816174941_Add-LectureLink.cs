using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddLectureLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Class_number",
                table: "ScheduleTeacherCourses");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "ScheduleTeacherCourses",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LectureLink",
                table: "ScheduleTeacherCourses",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "ScheduleTeacherCourses");

            migrationBuilder.DropColumn(
                name: "LectureLink",
                table: "ScheduleTeacherCourses");

            migrationBuilder.AddColumn<int>(
                name: "Class_number",
                table: "ScheduleTeacherCourses",
                type: "int",
                nullable: true);
        }
    }
}
