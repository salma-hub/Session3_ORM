using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Session3_ORM.Migrations
{
    /// <inheritdoc />
    public partial class addData2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "DateOfCreation", "Name", "Serial" },
                values: new object[,]
                {
                    { 10, new DateTime(2025, 9, 19, 18, 5, 58, 730, DateTimeKind.Local).AddTicks(3316), "HR", 1 },
                    { 20, new DateTime(2025, 9, 19, 18, 5, 58, 730, DateTimeKind.Local).AddTicks(3395), "PR", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 20);
        }
    }
}
