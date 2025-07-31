using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education_Platform.Migrations
{
    /// <inheritdoc />
    public partial class Addadmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Address", "BirthDate", "ConcurrencyStamp", "Email", "EmailConfirmed", "Gender", "LockoutEnabled", "LockoutEnd", "Name", "NormalizedEmail", "NormalizedUserName", "Password", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "Photo", "SSN", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "6dc6528a-b280-4770-9eae-82671ee81ef7", 0, null, null, "99d2bbc6-bc54-4248-a172-a77de3ae4430", "PlatformAdmin987@gmail.com", true, null, false, null, "Admin", "PLATFORMADMIN987@GMAIL.COM", "PLATFORMADMIN987@GMAIL.COM", "P@ssword123", "AQAAAAIAAYagAAAAEJfGdvWBeHvfAyjwn6J4BsXDTD/dtojncyQuBZuGC2sb7vQdxC/avd4PLLby6KOZzA==", null, false, null, "12345678901234", "55BF92C9EF0249CDA210D85D1A851BC9", false, "PlatformAdmin987@gmail.com" });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "Job", "Phone", "UserId" },
                values: new object[] { 111, "System Administrator", "01012345678", "6dc6528a-b280-4770-9eae-82671ee81ef7" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "08badfdc-a143-404f-81b4-255154b3c487", "6dc6528a-b280-4770-9eae-82671ee81ef7" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "08badfdc-a143-404f-81b4-255154b3c487", "6dc6528a-b280-4770-9eae-82671ee81ef7" });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "6dc6528a-b280-4770-9eae-82671ee81ef7");
        }
    }
}
