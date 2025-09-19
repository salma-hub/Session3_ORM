using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Session3_ORM.Migrations
{
    /// <inheritdoc />
    public partial class addData3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 10,
                column: "DateOfCreation",
                value: new DateTime(2025, 9, 19, 18, 6, 16, 808, DateTimeKind.Local).AddTicks(454));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 20,
                column: "DateOfCreation",
                value: new DateTime(2025, 9, 19, 18, 6, 16, 808, DateTimeKind.Local).AddTicks(517));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 10,
                column: "DateOfCreation",
                value: new DateTime(2025, 9, 19, 18, 5, 58, 730, DateTimeKind.Local).AddTicks(3316));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 20,
                column: "DateOfCreation",
                value: new DateTime(2025, 9, 19, 18, 5, 58, 730, DateTimeKind.Local).AddTicks(3395));
        }
    }
}
