using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCoursesPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Plans_PlanId",
                table: "Courses");

            migrationBuilder.DropIndex(
                name: "IX_Courses_PlanId",
                table: "Courses");

            migrationBuilder.DropColumn(
                name: "PlanId",
                table: "Courses");

            migrationBuilder.CreateTable(
                name: "coursesPlans",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false),
                    PlanId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coursesPlans", x => new { x.CourseId, x.PlanId });
                    table.ForeignKey(
                        name: "FK_coursesPlans_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_coursesPlans_Plans_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_coursesPlans_PlanId",
                table: "coursesPlans",
                column: "PlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "coursesPlans");

            migrationBuilder.AddColumn<int>(
                name: "PlanId",
                table: "Courses",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Courses_PlanId",
                table: "Courses",
                column: "PlanId");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Plans_PlanId",
                table: "Courses",
                column: "PlanId",
                principalTable: "Plans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
