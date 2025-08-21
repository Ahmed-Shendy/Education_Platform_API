using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTeacher_Discount_Code : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "total_Profit",
                table: "discount_Codes",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "total_Profit",
                table: "discount_Codes");
        }
    }
}
