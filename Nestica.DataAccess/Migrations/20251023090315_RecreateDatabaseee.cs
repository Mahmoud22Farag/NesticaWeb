using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nestica.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class RecreateDatabaseee : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1d8a836d-620e-4d54-a094-16de54c798b4", "1b4c2c8b-8541-473d-881f-fa0e7f21ef1e" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "1",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "84759278-2d28-430b-a930-76b65ecac44a", "0459c348-b845-4f27-8343-82d145491a34" });
        }
    }
}
