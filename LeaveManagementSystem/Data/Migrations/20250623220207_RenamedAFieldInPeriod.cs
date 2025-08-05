using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveManagementSystem.Data.Migrations
{
    /// <inheritdoc />
    public partial class RenamedAFieldInPeriod : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7f6466cc-e45f-49e3-94e5-56ddb49f240d",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a4ef8f2a-49f1-4750-b6bd-cef7680112c8", "AQAAAAIAAYagAAAAEJp6htMz99OibFw/i80OeHuZy+qfGjDZPI0RypRKanASWspHlQunYzZqEcd2xnojIQ==", "000bf31e-0820-4a60-bfcb-f74e4488e5a8" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "7f6466cc-e45f-49e3-94e5-56ddb49f240d",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5d738a56-3c51-4230-9ded-e2a5f05bbd8a", "AQAAAAIAAYagAAAAEDoHZnf9ZBU2fLLEOakxB7wPFV0tRLKXkl3bi3siZQic27m0nPVWAvZsgxiRB2KGqQ==", "b54c3992-488f-4336-882c-760b05f19eb5" });
        }
    }
}
