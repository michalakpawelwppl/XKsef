using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesInvoicePermissionsAndCommands : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoiceOperations_Kind",
                table: "SalesInvoiceOperations");

            migrationBuilder.CreateTable(
                name: "TenantPermissionOverrides",
                columns: table => new
                {
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Permission = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantPermissionOverrides", x => new { x.UserId, x.TenantId, x.Permission })
                        .Annotation("SqlServer:Clustered", false);
                    table.CheckConstraint("CK_TenantPermissionOverrides_Value", "[Value] IN (0,1,2)");
                    table.ForeignKey(
                        name: "FK_TenantPermissionOverrides_UserTenants_UserId_TenantId",
                        columns: x => new { x.UserId, x.TenantId },
                        principalTable: "UserTenants",
                        principalColumns: new[] { "UserId", "TenantId" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoiceOperations_Kind",
                table: "SalesInvoiceOperations",
                sql: "[Kind] BETWEEN 0 AND 5");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM TenantPermissionOverrides WITH(TABLOCKX,HOLDLOCK)) OR EXISTS (SELECT 1 FROM SalesInvoiceOperations WITH(TABLOCKX,HOLDLOCK) WHERE Kind>3 OR HashVersion<>'sales-invoice/v1') THROW 51035,'Unsafe rollback: preserve permission overrides and versioned operations; use a verified backup.',1;");
            migrationBuilder.DropTable(
                name: "TenantPermissionOverrides");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoiceOperations_Kind",
                table: "SalesInvoiceOperations");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoiceOperations_Kind",
                table: "SalesInvoiceOperations",
                sql: "[Kind] BETWEEN 0 AND 3");
        }
    }
}
