using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedUserRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ad2bcf0c-20db-474f-8407-5a6b159518ba", null, "Administrator", "ADMINISTRATOR" },
                    { "bd2bcf0c-20db-474f-8407-5a6b159518bb", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "3781efa7-66dc-47f0-860f-e506d04102e4", 0, "97a94346-2adb-4d7f-957b-4b87bef9c8fc", "admin@localhost.com", true, "Admin", "User", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEC9tIkAck02c+z7QKknPPmahOPULAugbNxtUTG7lxHqhWsWKQ5WxtpsnwgjcC6vwQw==", null, false, "f8b9b42b-8f5c-40a5-8124-0458db69b231", false, "admin@localhost.com" });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(475), new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(488) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(491), new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(491) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(666), new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(667) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(669), new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(669) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(739), new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(739) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(741), new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(741) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(743), new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(743) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(744), new DateTime(2025, 11, 26, 12, 17, 48, 610, DateTimeKind.Local).AddTicks(745) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bd2bcf0c-20db-474f-8407-5a6b159518bb");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ad2bcf0c-20db-474f-8407-5a6b159518ba");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3781efa7-66dc-47f0-860f-e506d04102e4");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(2796), new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(2806) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(2809), new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(2809) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(2990), new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(2991) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(2993), new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(2993) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(3061), new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(3062) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(3063), new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(3064) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(3065), new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(3066) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(3067), new DateTime(2025, 11, 26, 11, 32, 40, 298, DateTimeKind.Local).AddTicks(3067) });
        }
    }
}
