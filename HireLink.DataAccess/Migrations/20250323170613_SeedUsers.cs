using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HireLink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "FullName", "IsVerified", "OtpCode", "OtpExpiry", "PasswordHash", "RefreshToken", "RefreshTokenExpiry", "Role", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 3, 23, 17, 6, 13, 106, DateTimeKind.Utc).AddTicks(3500), "johndoe@example.com", "John Doe", false, null, null, "", null, null, "JobSeeker", "Active", null },
                    { 2, new DateTime(2025, 3, 23, 17, 6, 13, 106, DateTimeKind.Utc).AddTicks(3500), "janesmith@example.com", "Jane Smith", false, null, null, "", null, null, "JobSeeker", "Active", null },
                    { 3, new DateTime(2025, 3, 23, 17, 6, 13, 106, DateTimeKind.Utc).AddTicks(3500), "alice@example.com", "Alice Johnson", false, null, null, "", null, null, "JobSeeker", "Active", null },
                    { 4, new DateTime(2025, 3, 23, 17, 6, 13, 106, DateTimeKind.Utc).AddTicks(3500), "bob@example.com", "Bob Williams", false, null, null, "", null, null, "JobSeeker", "Active", null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);
        }
    }
}
