using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVatPreferencesAndReferenceSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CurrencyReference",
                table: "SalesInvoices",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExemptionMode",
                table: "SalesInvoiceLines",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExemptionReference",
                table: "SalesInvoiceLines",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExemptionReferenceId",
                table: "SalesInvoiceLines",
                type: "nvarchar(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TaxSelectionOrigin",
                table: "SalesInvoiceLines",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VatReference",
                table: "SalesInvoiceLines",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VatPreferences",
                columns: table => new
                {
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    SettingsJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VatPreferences", x => new { x.TenantId, x.UserId });
                    table.CheckConstraint("CK_VatPreferences_Json", "ISJSON([SettingsJson])=1");
                    table.ForeignKey(
                        name: "FK_VatPreferences_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM VatPreferences) OR EXISTS (SELECT 1 FROM SalesInvoices WHERE CurrencyReference IS NOT NULL) OR EXISTS (SELECT 1 FROM SalesInvoiceLines WHERE VatReference IS NOT NULL OR ExemptionReference IS NOT NULL) THROW 51068, 'Cannot remove persisted VAT preferences or reference snapshots.', 1;");
            migrationBuilder.DropTable(
                name: "VatPreferences");

            migrationBuilder.DropColumn(
                name: "CurrencyReference",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "ExemptionMode",
                table: "SalesInvoiceLines");

            migrationBuilder.DropColumn(
                name: "ExemptionReference",
                table: "SalesInvoiceLines");

            migrationBuilder.DropColumn(
                name: "ExemptionReferenceId",
                table: "SalesInvoiceLines");

            migrationBuilder.DropColumn(
                name: "TaxSelectionOrigin",
                table: "SalesInvoiceLines");

            migrationBuilder.DropColumn(
                name: "VatReference",
                table: "SalesInvoiceLines");
        }
    }
}
