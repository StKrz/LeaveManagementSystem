using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LeaveManagementSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedingDefaultRolesandUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "0ed8a087-7513-46ef-9804-39b6d23949e9", null, "Administrator", "ADMINISTRATOR" },
                    { "c7b801ec-ceef-440c-896a-7a1a8e578bce", null, "Employee", "EMPLOYEE" },
                    { "cfe3d217-a9c5-41e0-b199-7178d7e92b03", null, "Supervisor", "SUPERVISOR" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "089034fa-7807-4c60-bf64-29bed9a2301d", 0, "e4aaa0dd-82e6-4f30-aede-1492c539e827", "admin@localhost.com", true, false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEIIVV8iNrBergGNw1ZTmtxUG67W0dJSczIPz/tzFWw9up+R4NSy25PKW6zjRa1qRug==", null, false, "694ebb3c-aecb-49ba-ac03-feb486643f96", false, "admin@localhost.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "0ed8a087-7513-46ef-9804-39b6d23949e9", "089034fa-7807-4c60-bf64-29bed9a2301d" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c7b801ec-ceef-440c-896a-7a1a8e578bce");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "cfe3d217-a9c5-41e0-b199-7178d7e92b03");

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
        }
    }
}
