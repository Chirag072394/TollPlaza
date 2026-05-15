using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TollSystem.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTollLogTimestampUtc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TollLogs_TimestampUtc",
                table: "TollLogs");

            migrationBuilder.DropColumn(
                name: "TimestampUtc",
                table: "TollLogs");

            migrationBuilder.CreateIndex(
                name: "IX_TollLogs_CreatedAtUtc",
                table: "TollLogs",
                column: "CreatedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TollLogs_CreatedAtUtc",
                table: "TollLogs");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "TimestampUtc",
                table: "TollLogs",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.CreateIndex(
                name: "IX_TollLogs_TimestampUtc",
                table: "TollLogs",
                column: "TimestampUtc");
        }
    }
}
