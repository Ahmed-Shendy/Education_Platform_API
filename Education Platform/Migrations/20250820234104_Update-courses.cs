using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class Updatecourses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseDetails_school_Classes_School_ClassId",
                table: "CourseDetails");

            migrationBuilder.DropIndex(
                name: "IX_CourseDetails_School_ClassId",
                table: "CourseDetails");

            migrationBuilder.DropColumn(
                name: "School_ClassId",
                table: "CourseDetails");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "School_ClassId",
                table: "CourseDetails",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseDetails_School_ClassId",
                table: "CourseDetails",
                column: "School_ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseDetails_school_Classes_School_ClassId",
                table: "CourseDetails",
                column: "School_ClassId",
                principalTable: "school_Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
