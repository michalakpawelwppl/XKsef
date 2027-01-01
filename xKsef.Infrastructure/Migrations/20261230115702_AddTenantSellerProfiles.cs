using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantSellerProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TenantSellerProfiles",
                columns: table => new
                {
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TenantSellerProfiles", x => x.TenantId);
                    table.CheckConstraint("CK_TenantSellerProfiles_Audit", "[UpdatedAt]>=[CreatedAt] AND LEN([CreatedBy])>0 AND LEN([UpdatedBy])>0 AND [TenantId]<>'00000000-0000-0000-0000-000000000000'");
                    table.CheckConstraint("CK_TenantSellerProfiles_Data", "CASE WHEN ISJSON([Data])=1 THEN CASE WHEN LEFT(LTRIM([Data]),1)='{' AND JSON_VALUE([Data],'$.Version')='1' AND JSON_VALUE([Data],'$.Version') IS NOT NULL THEN 1 ELSE 0 END ELSE 0 END=1");
                    table.ForeignKey(
                        name: "FK_TenantSellerProfiles_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF EXISTS(SELECT 1 FROM [TenantSellerProfiles]) OR EXISTS(SELECT 1 FROM [TenantPermissionOverrides] WHERE [Permission]=N'SellerProfile.Manage') THROW 51171, 'Seller profile data or grants prevent a destructive downgrade. Restore or roll forward with compatible binaries.', 1;");
            migrationBuilder.DropTable(
                name: "TenantSellerProfiles");
        }
    }
}
