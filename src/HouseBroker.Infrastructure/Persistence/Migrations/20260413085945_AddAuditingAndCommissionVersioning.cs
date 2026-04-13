using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HouseBroker.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditingAndCommissionVersioning : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CommissionRateRules_SlabKey",
                table: "CommissionRateRules");

            migrationBuilder.RenameColumn(
                name: "ModifiedUtc",
                table: "PropertyListings",
                newName: "LastUpdatedOnUtc");

            migrationBuilder.RenameColumn(
                name: "CreatedUtc",
                table: "PropertyListings",
                newName: "CreatedOnUtc");

            migrationBuilder.RenameColumn(
                name: "LastUpdatedUtc",
                table: "CommissionRateRules",
                newName: "EffectiveFromUtc");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CommissionCalculatedOnUtc",
                table: "PropertyListings",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<int>(
                name: "CommissionRuleVersion",
                table: "PropertyListings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "PropertyListings",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<string>(
                name: "LastUpdatedBy",
                table: "PropertyListings",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "PropertyImages",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedOnUtc",
                table: "PropertyImages",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<string>(
                name: "LastUpdatedBy",
                table: "PropertyImages",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastUpdatedOnUtc",
                table: "PropertyImages",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "CommissionRateRules",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "system");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CreatedOnUtc",
                table: "CommissionRateRules",
                type: "datetimeoffset",
                nullable: false,
                defaultValue: new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)));

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "EffectiveToUtc",
                table: "CommissionRateRules",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "CommissionRateRules",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "LastUpdatedBy",
                table: "CommissionRateRules",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LastUpdatedOnUtc",
                table: "CommissionRateRules",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Version",
                table: "CommissionRateRules",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(
                """
                UPDATE PropertyListings
                SET CreatedBy = 'system'
                WHERE CreatedBy IS NULL OR CreatedBy = '';

                UPDATE PropertyImages
                SET CreatedBy = 'system'
                WHERE CreatedBy IS NULL OR CreatedBy = '';

                UPDATE CommissionRateRules
                SET CreatedBy = 'system'
                WHERE CreatedBy IS NULL OR CreatedBy = '';

                UPDATE CommissionRateRules
                SET IsActive = 1
                WHERE IsActive = 0;

                UPDATE CommissionRateRules
                SET Version = 1
                WHERE Version <= 0;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_CommissionRateRules_SlabKey_IsActive_EffectiveFromUtc",
                table: "CommissionRateRules",
                columns: new[] { "SlabKey", "IsActive", "EffectiveFromUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CommissionRateRules_SlabKey_Version",
                table: "CommissionRateRules",
                columns: new[] { "SlabKey", "Version" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_CommissionRateRules_SlabKey_IsActive_EffectiveFromUtc",
                table: "CommissionRateRules");

            migrationBuilder.DropIndex(
                name: "IX_CommissionRateRules_SlabKey_Version",
                table: "CommissionRateRules");

            migrationBuilder.DropColumn(
                name: "CommissionCalculatedOnUtc",
                table: "PropertyListings");

            migrationBuilder.DropColumn(
                name: "CommissionRuleVersion",
                table: "PropertyListings");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "PropertyListings");

            migrationBuilder.DropColumn(
                name: "LastUpdatedBy",
                table: "PropertyListings");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "PropertyImages");

            migrationBuilder.DropColumn(
                name: "CreatedOnUtc",
                table: "PropertyImages");

            migrationBuilder.DropColumn(
                name: "LastUpdatedBy",
                table: "PropertyImages");

            migrationBuilder.DropColumn(
                name: "LastUpdatedOnUtc",
                table: "PropertyImages");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CommissionRateRules");

            migrationBuilder.DropColumn(
                name: "CreatedOnUtc",
                table: "CommissionRateRules");

            migrationBuilder.DropColumn(
                name: "EffectiveToUtc",
                table: "CommissionRateRules");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "CommissionRateRules");

            migrationBuilder.DropColumn(
                name: "LastUpdatedBy",
                table: "CommissionRateRules");

            migrationBuilder.DropColumn(
                name: "LastUpdatedOnUtc",
                table: "CommissionRateRules");

            migrationBuilder.DropColumn(
                name: "Version",
                table: "CommissionRateRules");

            migrationBuilder.RenameColumn(
                name: "LastUpdatedOnUtc",
                table: "PropertyListings",
                newName: "ModifiedUtc");

            migrationBuilder.RenameColumn(
                name: "CreatedOnUtc",
                table: "PropertyListings",
                newName: "CreatedUtc");

            migrationBuilder.RenameColumn(
                name: "EffectiveFromUtc",
                table: "CommissionRateRules",
                newName: "LastUpdatedUtc");

            migrationBuilder.CreateIndex(
                name: "IX_CommissionRateRules_SlabKey",
                table: "CommissionRateRules",
                column: "SlabKey",
                unique: true);
        }
    }
}
