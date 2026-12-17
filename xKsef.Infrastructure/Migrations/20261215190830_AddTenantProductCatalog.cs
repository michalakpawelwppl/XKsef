using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantProductCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    Kind = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true, collation: "Latin1_General_100_CI_AS_SC"),
                    Gtin = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreationHashVersion = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    CreationPayloadHash = table.Column<byte[]>(type: "binary(32)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.UniqueConstraint("AK_Products_TenantId_Id", x => new { x.TenantId, x.Id });
                    table.CheckConstraint("CK_Products_Code", "[Code] IS NULL OR LEN([Code]) > 0");
                    table.CheckConstraint("CK_Products_Data", "ISJSON([Data]) = 1");
                    table.CheckConstraint("CK_Products_Kind", "[Kind] IN ('Product','Service')");
                    table.CheckConstraint("CK_Products_Name", "LEN([Name]) > 0");
                    table.ForeignKey(
                        name: "FK_Products_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductPrices",
                columns: table => new
                {
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProductId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(22,8)", precision: 22, scale: 8, nullable: false),
                    PriceBasis = table.Column<int>(type: "int", nullable: false),
                    CurrencyReference = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductPrices", x => new { x.TenantId, x.ProductId, x.Currency });
                    table.CheckConstraint("CK_ProductPrices_Amount", "[Amount] >= 0");
                    table.CheckConstraint("CK_ProductPrices_Basis", "[PriceBasis] IN (0,1)");
                    table.ForeignKey(
                        name: "FK_ProductPrices_Products_TenantId_ProductId",
                        columns: x => new { x.TenantId, x.ProductId },
                        principalTable: "Products",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_TenantId_Code",
                table: "Products",
                columns: new[] { "TenantId", "Code" },
                unique: true,
                filter: "[Code] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Products_TenantId_Gtin_Id",
                table: "Products",
                columns: new[] { "TenantId", "Gtin", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_TenantId_IsActive_Name_Id",
                table: "Products",
                columns: new[] { "TenantId", "IsActive", "Name", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_Products_TenantId_Name_Id",
                table: "Products",
                columns: new[] { "TenantId", "Name", "Id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM Products) OR EXISTS (SELECT 1 FROM ProductPrices) OR EXISTS (SELECT 1 FROM TenantPermissionOverrides WHERE Permission IN ('Products.Read','Products.Write','Products.ChangeActiveStatus')) THROW 51160, 'Cannot discard product catalog data or permission overrides.', 1;");
            migrationBuilder.DropTable(
                name: "ProductPrices");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
