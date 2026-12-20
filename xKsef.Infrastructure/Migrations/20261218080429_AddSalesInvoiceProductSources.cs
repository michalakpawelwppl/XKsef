using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesInvoiceProductSources : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoiceHistorySnapshots_Format",
                table: "SalesInvoiceHistorySnapshots");

            migrationBuilder.AddColumn<string>(
                name: "ProductSourceSnapshot",
                table: "SalesInvoiceLines",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SourceProductId",
                table: "SalesInvoiceLines",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CreationSource",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceLines_TenantId_SourceProductId",
                table: "SalesInvoiceLines",
                columns: new[] { "TenantId", "SourceProductId" },
                filter: "[SourceProductId] IS NOT NULL");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoiceLines_ProductSource",
                table: "SalesInvoiceLines",
                sql: "[ProductSourceSnapshot] IS NULL OR ISJSON([ProductSourceSnapshot]) = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoiceHistorySnapshots_Format",
                table: "SalesInvoiceHistorySnapshots",
                sql: "(([FormatVersion]=1 AND JSON_VALUE([Json],'$.Version')='1') OR ([FormatVersion]=2 AND JSON_VALUE([Json],'$.Version')='2')) AND ISJSON([Json])=1 AND JSON_VALUE([Json],'$.Version') IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.TenantId')) IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.TenantId'))=[TenantId] AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.InvoiceId')) IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.InvoiceId'))=[InvoiceId]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_CreationSource",
                table: "Products",
                sql: "[CreationSource] IS NULL OR ISJSON([CreationSource]) = 1");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceLines_Products_TenantId_SourceProductId",
                table: "SalesInvoiceLines",
                columns: new[] { "TenantId", "SourceProductId" },
                principalTable: "Products",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM SalesInvoiceLines WHERE SourceProductId IS NOT NULL OR ProductSourceSnapshot IS NOT NULL) OR EXISTS (SELECT 1 FROM Products WHERE CreationSource IS NOT NULL) OR EXISTS (SELECT 1 FROM SalesInvoiceHistorySnapshots WHERE FormatVersion=2) OR EXISTS (SELECT 1 FROM SalesInvoiceApprovals WHERE JSON_VALUE(SnapshotJson,'$.ProjectionVersion')='fa3-model-v3') OR EXISTS (SELECT 1 FROM SalesInvoiceOperations WHERE HashVersion='sales-invoice/v4') THROW 51161, 'Cannot discard sales invoice product sources or their historical formats.', 1;");
            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoiceLines_Products_TenantId_SourceProductId",
                table: "SalesInvoiceLines");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoiceLines_TenantId_SourceProductId",
                table: "SalesInvoiceLines");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoiceLines_ProductSource",
                table: "SalesInvoiceLines");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoiceHistorySnapshots_Format",
                table: "SalesInvoiceHistorySnapshots");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_CreationSource",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ProductSourceSnapshot",
                table: "SalesInvoiceLines");

            migrationBuilder.DropColumn(
                name: "SourceProductId",
                table: "SalesInvoiceLines");

            migrationBuilder.DropColumn(
                name: "CreationSource",
                table: "Products");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoiceHistorySnapshots_Format",
                table: "SalesInvoiceHistorySnapshots",
                sql: "[FormatVersion]=1 AND ISJSON([Json])=1 AND JSON_VALUE([Json],'$.Version') IS NOT NULL AND JSON_VALUE([Json],'$.Version')='1' AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.TenantId')) IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.TenantId'))=[TenantId] AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.InvoiceId')) IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.InvoiceId'))=[InvoiceId]");
        }
    }
}
