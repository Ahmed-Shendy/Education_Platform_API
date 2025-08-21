using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class UpdateParent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Capacity",
                table: "school_Classes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "Job_DiscountIdApply",
                table: "Parents",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Job_DiscountNameApply",
                table: "Parents",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Job_DiscountIdApply",
                table: "Parents");

            migrationBuilder.DropColumn(
                name: "Job_DiscountNameApply",
                table: "Parents");

            migrationBuilder.AlterColumn<int>(
                name: "Capacity",
                table: "school_Classes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
