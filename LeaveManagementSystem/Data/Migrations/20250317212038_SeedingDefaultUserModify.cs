using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveManagementSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedingDefaultUserModify : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "0ed8a087-7513-46ef-9804-39b6d23949e9", "089034fa-7807-4c60-bf64-29bed9a2301d" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0ed8a087-7513-46ef-9804-39b6d23949e9");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "089034fa-7807-4c60-bf64-29bed9a2301d");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "81486ff7-842c-4ecc-ae08-08afd3472c68", null, "Administrator", "ADMINISTRATOR" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "DateOfBirth", "Email", "EmailConfirmed", "Firstname", "Lastname", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "7f6466cc-e45f-49e3-94e5-56ddb49f240d", 0, "6c01f352-f4a3-45a9-92bc-040cf8536e94", new DateOnly(1950, 12, 1), "admin@localhost.com", true, "Default", "Admin", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAECRweZtWv6/8z13eyAdDrVpxBnXM23xEZRCrreE/w4x5vZwR1lhVf/2naIXAmYSAfQ==", null, false, "2cce5033-0418-42b5-bcf3-c74f8f54d264", false, "admin@localhost.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "81486ff7-842c-4ecc-ae08-08afd3472c68", "7f6466cc-e45f-49e3-94e5-56ddb49f240d" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "81486ff7-842c-4ecc-ae08-08afd3472c68", "7f6466cc-e45f-49e3-94e5-56ddb49f240d" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "81486ff7-842c-4ecc-ae08-08afd3472c68");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7f6466cc-e45f-49e3-94e5-56ddb49f240d");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "0ed8a087-7513-46ef-9804-39b6d23949e9", null, "Administrator", "ADMINISTRATOR" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "DateOfBirth", "Email", "EmailConfirmed", "Firstname", "Lastname", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "089034fa-7807-4c60-bf64-29bed9a2301d", 0, "b36fd65b-ac0c-4e09-bfa2-5377d26442e6", new DateOnly(1950, 12, 1), "admin@localhost.com", true, "Default", "Admin", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEJ8EXHhOFSICCTRxdX06tCDKw7BhfF1RJzNUpEVMWLUL+sr8futAH42Jgyuw1fffRQ==", null, false, "154330eb-36ab-4047-a757-dc3a7c4f1882", false, "admin@localhost.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "0ed8a087-7513-46ef-9804-39b6d23949e9", "089034fa-7807-4c60-bf64-29bed9a2301d" });
        }
    }
}
