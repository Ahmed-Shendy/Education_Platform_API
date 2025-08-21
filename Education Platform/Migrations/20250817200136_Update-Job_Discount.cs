using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class UpdateJob_Discount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Parents_job_Discounts_Job_DiscountId",
                table: "Parents");

            migrationBuilder.AddForeignKey(
                name: "FK_Parents_job_Discounts_Job_DiscountId",
                table: "Parents",
                column: "Job_DiscountId",
                principalTable: "job_Discounts",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Parents_job_Discounts_Job_DiscountId",
                table: "Parents");

            migrationBuilder.AddForeignKey(
                name: "FK_Parents_job_Discounts_Job_DiscountId",
                table: "Parents",
                column: "Job_DiscountId",
                principalTable: "job_Discounts",
                principalColumn: "Id");
        }
    }
}
