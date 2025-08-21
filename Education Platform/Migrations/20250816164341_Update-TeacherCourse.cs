using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTeacherCourse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "teaherAndSchoolClasses");

            migrationBuilder.AddColumn<int>(
                name: "School_ClassId",
                table: "TeacherCourses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCourses_School_ClassId",
                table: "TeacherCourses",
                column: "School_ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_TeacherCourses_school_Classes_School_ClassId",
                table: "TeacherCourses",
                column: "School_ClassId",
                principalTable: "school_Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeacherCourses_school_Classes_School_ClassId",
                table: "TeacherCourses");

            migrationBuilder.DropIndex(
                name: "IX_TeacherCourses_School_ClassId",
                table: "TeacherCourses");

            migrationBuilder.DropColumn(
                name: "School_ClassId",
                table: "TeacherCourses");

            migrationBuilder.CreateTable(
                name: "teaherAndSchoolClasses",
                columns: table => new
                {
                    TeacherId = table.Column<int>(type: "int", nullable: false),
                    School_ClassId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teaherAndSchoolClasses", x => new { x.TeacherId, x.School_ClassId });
                    table.ForeignKey(
                        name: "FK_teaherAndSchoolClasses_Teachers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Teachers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_teaherAndSchoolClasses_school_Classes_School_ClassId",
                        column: x => x.School_ClassId,
                        principalTable: "school_Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_teaherAndSchoolClasses_School_ClassId",
                table: "teaherAndSchoolClasses",
                column: "School_ClassId");
        }
    }
}
