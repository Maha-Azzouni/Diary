using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DiaryApp.Migrations
{
    /// <inheritdoc />
    public partial class AddedDataDiaryEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "Id", "Content", "CreateTime", "Title" },
                values: new object[,]
                {
                    { 1, "Today I started my new diary app project. I'm excited to see how it turns out!", new DateTime(2026, 4, 6, 17, 59, 13, 22, DateTimeKind.Local).AddTicks(5410), "My First Diary Entry" },
                    { 2, "Went Running with my friends.", new DateTime(2026, 4, 6, 17, 59, 13, 22, DateTimeKind.Local).AddTicks(6078), "Went Running" },
                    { 3, "Had a great day with my family.", new DateTime(2026, 4, 6, 17, 59, 13, 22, DateTimeKind.Local).AddTicks(6083), "Had a Great Day" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
