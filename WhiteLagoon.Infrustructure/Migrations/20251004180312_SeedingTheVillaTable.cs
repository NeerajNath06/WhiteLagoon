using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WhiteLagoon.Infrustructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedingTheVillaTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Villas",
                columns: new[] { "Id", "CreatedDate", "Description", "ImageUrl", "Name", "Occupancy", "Price", "Sqft", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 4, 23, 33, 11, 754, DateTimeKind.Local).AddTicks(2253), "A luxurious villa with stunning sea views.", "https://placehold.co/600x400", "Royal Villa", 4, 500.0, 550, null },
                    { 2, new DateTime(2025, 10, 4, 23, 33, 11, 754, DateTimeKind.Local).AddTicks(2273), "A premium villa with a private pool and modern amenities.", "https://placehold.co/600x401", "Premium Pool Villa", 4, 300.0, 550, null },
                    { 3, new DateTime(2025, 10, 4, 23, 33, 11, 754, DateTimeKind.Local).AddTicks(2276), "A luxurious villa with a private pool and elegant design.", "https://placehold.co/600x402", "Luxury Pool Villa", 4, 200.0, 550, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Villas",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
