using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddMaxStudentlevel2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_school_Classes_StudyLevels_StudyLevelId",
                table: "school_Classes");

            migrationBuilder.RenameColumn(
                name: "MaxStudntCount",
                table: "StudyLevels",
                newName: "MaxStudntNumber");

            migrationBuilder.AlterColumn<int>(
                name: "StudyLevelId",
                table: "school_Classes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_school_Classes_StudyLevels_StudyLevelId",
                table: "school_Classes",
                column: "StudyLevelId",
                principalTable: "StudyLevels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_school_Classes_StudyLevels_StudyLevelId",
                table: "school_Classes");

            migrationBuilder.RenameColumn(
                name: "MaxStudntNumber",
                table: "StudyLevels",
                newName: "MaxStudntCount");

            migrationBuilder.AlterColumn<int>(
                name: "StudyLevelId",
                table: "school_Classes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_school_Classes_StudyLevels_StudyLevelId",
                table: "school_Classes",
                column: "StudyLevelId",
                principalTable: "StudyLevels",
                principalColumn: "Id");
        }
    }
}
