using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class createStudentApplyParentPhones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_studentApplies_ParentId",
                table: "studentApplies",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_studentApplies_Parents_ParentId",
                table: "studentApplies",
                column: "ParentId",
                principalTable: "Parents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_studentApplies_Parents_ParentId",
                table: "studentApplies");

            migrationBuilder.DropIndex(
                name: "IX_studentApplies_ParentId",
                table: "studentApplies");
        }
    }
}
