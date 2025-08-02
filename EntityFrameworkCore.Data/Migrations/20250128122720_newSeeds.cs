using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EntityFrameworkCore.Data.Migrations
{
    /// <inheritdoc />
    public partial class newSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Leagues",
                columns: new[] { "Id", "CreatedBy", "CreatedDate", "ModifyBy", "ModifyDate", "Name" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2025, 1, 25, 12, 32, 30, 924, DateTimeKind.Utc), null, new DateOnly(1, 1, 1), "Premier League" },
                    { 2, null, new DateTime(2025, 1, 25, 12, 32, 30, 924, DateTimeKind.Utc), null, new DateOnly(1, 1, 1), "II-er Liga" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Leagues",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Leagues",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
