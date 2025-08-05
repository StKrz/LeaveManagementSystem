using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveManagementSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class ExtendedUserTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "DateOfBirth",
                table: "AspNetUsers",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<string>(
                name: "Firstname",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Lastname",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "089034fa-7807-4c60-bf64-29bed9a2301d",
                columns: new[] { "ConcurrencyStamp", "DateOfBirth", "Firstname", "Lastname", "PasswordHash", "SecurityStamp" },
                values: new object[] { "b36fd65b-ac0c-4e09-bfa2-5377d26442e6", new DateOnly(1950, 12, 1), "Default", "Admin", "AQAAAAIAAYagAAAAEJ8EXHhOFSICCTRxdX06tCDKw7BhfF1RJzNUpEVMWLUL+sr8futAH42Jgyuw1fffRQ==", "154330eb-36ab-4047-a757-dc3a7c4f1882" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateOfBirth",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Firstname",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Lastname",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "089034fa-7807-4c60-bf64-29bed9a2301d",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e4aaa0dd-82e6-4f30-aede-1492c539e827", "AQAAAAIAAYagAAAAEIIVV8iNrBergGNw1ZTmtxUG67W0dJSczIPz/tzFWw9up+R4NSy25PKW6zjRa1qRug==", "694ebb3c-aecb-49ba-ac03-feb486643f96" });
        }
    }
}
