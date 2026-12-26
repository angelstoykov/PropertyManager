using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PropertyManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLeaseContractDates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveFrom",
                table: "Leases",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "EffectiveTo",
                table: "Leases",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsIndefinite",
                table: "Leases",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "SignedAt",
                table: "Leases",
                type: "date",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "TermMonths",
                table: "Leases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("""
                UPDATE Leases
                SET
                    SignedAt = StartDate,
                    EffectiveFrom = StartDate,
                    TermMonths = 12,
                    IsIndefinite = 0,
                    EffectiveTo = DATEADD(DAY, -1,
                        CASE
                            WHEN DAY(StartDate) <= DAY(EOMONTH(DATEFROMPARTS(YEAR(StartDate) + 1, MONTH(StartDate), 1)))
                                THEN DATEFROMPARTS(YEAR(StartDate) + 1, MONTH(StartDate), DAY(StartDate))
                            ELSE DATEADD(MONTH, DATEDIFF(MONTH, 0, DATEFROMPARTS(YEAR(StartDate) + 1, MONTH(StartDate), 1)) + 1, 0)
                        END);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EffectiveFrom",
                table: "Leases");

            migrationBuilder.DropColumn(
                name: "EffectiveTo",
                table: "Leases");

            migrationBuilder.DropColumn(
                name: "IsIndefinite",
                table: "Leases");

            migrationBuilder.DropColumn(
                name: "SignedAt",
                table: "Leases");

            migrationBuilder.DropColumn(
                name: "TermMonths",
                table: "Leases");
        }
    }
}
