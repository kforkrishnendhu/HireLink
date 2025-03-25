using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HireLink.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class passwordresettoken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordResetToken",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetTokenExpiry",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordResetToken", "ResetTokenExpiry" },
                values: new object[] { new DateTime(2025, 3, 23, 19, 19, 47, 880, DateTimeKind.Utc).AddTicks(9700), null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordResetToken", "ResetTokenExpiry" },
                values: new object[] { new DateTime(2025, 3, 23, 19, 19, 47, 880, DateTimeKind.Utc).AddTicks(9710), null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "CreatedAt", "PasswordResetToken", "ResetTokenExpiry" },
                values: new object[] { new DateTime(2025, 3, 23, 19, 19, 47, 880, DateTimeKind.Utc).AddTicks(9710), null, null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "CreatedAt", "PasswordResetToken", "ResetTokenExpiry" },
                values: new object[] { new DateTime(2025, 3, 23, 19, 19, 47, 880, DateTimeKind.Utc).AddTicks(9710), null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordResetToken",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ResetTokenExpiry",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 3, 23, 17, 6, 13, 106, DateTimeKind.Utc).AddTicks(3500));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 3, 23, 17, 6, 13, 106, DateTimeKind.Utc).AddTicks(3500));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 3, 23, 17, 6, 13, 106, DateTimeKind.Utc).AddTicks(3500));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 3, 23, 17, 6, 13, 106, DateTimeKind.Utc).AddTicks(3500));
        }
    }
}
