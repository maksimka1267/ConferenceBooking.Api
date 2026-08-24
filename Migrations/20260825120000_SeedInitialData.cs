using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConferenceBooking.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        // Fixed ids so the seed is deterministic and idempotent-friendly across environments.
        private static readonly Guid HallAId = new("11111111-1111-1111-1111-111111111111");
        private static readonly Guid HallBId = new("22222222-2222-2222-2222-222222222222");
        private static readonly Guid HallCId = new("33333333-3333-3333-3333-333333333333");

        private static readonly DateTime SeedDate = new(2026, 8, 25, 0, 0, 0, DateTimeKind.Utc);

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ConferenceHalls",
                columns: new[] { "Id", "Name", "Capacity", "HourlyRate", "CreatedAt", "UpdatedAt" },
                values: new object[,]
                {
                    { HallAId, "Зал А", 50, 2000m, SeedDate, SeedDate },
                    { HallBId, "Зал B", 100, 3500m, SeedDate, SeedDate },
                    { HallCId, "Зал C", 30, 1500m, SeedDate, SeedDate }
                });

            migrationBuilder.InsertData(
                table: "AdditionalServices",
                columns: new[] { "Id", "Name", "Price", "ConferenceHallId", "CreatedAt", "UpdatedAt" },
                values: new object[,]
                {
                    // Зал А
                    { Guid.NewGuid(), "Проєктор", 500m, HallAId, SeedDate, SeedDate },
                    { Guid.NewGuid(), "Wi-Fi", 300m, HallAId, SeedDate, SeedDate },
                    { Guid.NewGuid(), "Звук", 700m, HallAId, SeedDate, SeedDate },

                    // Зал B
                    { Guid.NewGuid(), "Проєктор", 500m, HallBId, SeedDate, SeedDate },
                    { Guid.NewGuid(), "Wi-Fi", 300m, HallBId, SeedDate, SeedDate },
                    { Guid.NewGuid(), "Звук", 700m, HallBId, SeedDate, SeedDate },

                    // Зал C
                    { Guid.NewGuid(), "Проєктор", 500m, HallCId, SeedDate, SeedDate },
                    { Guid.NewGuid(), "Wi-Fi", 300m, HallCId, SeedDate, SeedDate },
                    { Guid.NewGuid(), "Звук", 700m, HallCId, SeedDate, SeedDate }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AdditionalServices",
                keyColumn: "ConferenceHallId",
                keyValues: new object[] { HallAId, HallBId, HallCId });

            migrationBuilder.DeleteData(
                table: "ConferenceHalls",
                keyColumn: "Id",
                keyValues: new object[] { HallAId, HallBId, HallCId });
        }
    }
}
