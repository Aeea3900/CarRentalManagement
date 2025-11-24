using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Colour",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9419), new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9431), "Black", "System" },
                    { 2, "System", new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9434), new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9434), "Blue", "System" }
                });

            migrationBuilder.InsertData(
                table: "Make",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9601), new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9601), "BMW", "System" },
                    { 2, "System", new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9603), new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9603), "Toyota", "System" }
                });

            migrationBuilder.InsertData(
                table: "Model",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9665), new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9665), "i4", "System" },
                    { 2, "System", new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9667), new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9667), "X5", "System" },
                    { 3, "System", new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9668), new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9669), "Prius", "System" },
                    { 4, "System", new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9670), new DateTime(2025, 11, 24, 14, 33, 58, 251, DateTimeKind.Local).AddTicks(9670), "C-HR", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
