using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddCourseCartoon_video : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cartoon_video",
                table: "CourseDetails");

            migrationBuilder.CreateTable(
                name: "courseCartoon_Videos",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    Lecture = table.Column<int>(type: "int", nullable: false),
                    Cartoon_video = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_courseCartoon_Videos", x => new { x.CourseId, x.Lecture });
                    table.ForeignKey(
                        name: "FK_courseCartoon_Videos_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "courseCartoon_Videos");

            migrationBuilder.AddColumn<string>(
                name: "Cartoon_video",
                table: "CourseDetails",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
