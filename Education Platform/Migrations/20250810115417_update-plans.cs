using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class updateplans : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Plans_PlanId",
                table: "Courses");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Plans_PlanId",
                table: "Courses",
                column: "PlanId",
                principalTable: "Plans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Courses_Plans_PlanId",
                table: "Courses");

            migrationBuilder.AddForeignKey(
                name: "FK_Courses_Plans_PlanId",
                table: "Courses",
                column: "PlanId",
                principalTable: "Plans",
                principalColumn: "Id");
        }
    }
}
