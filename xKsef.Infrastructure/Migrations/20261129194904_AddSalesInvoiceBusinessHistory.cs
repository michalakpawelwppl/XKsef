using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesInvoiceBusinessHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceNumberReservations_SalesInvoices_TenantId_InvoiceId",
                table: "InvoiceNumberReservations");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoiceApprovals_SalesInvoices_TenantId_SalesInvoiceId",
                table: "SalesInvoiceApprovals");

            migrationBuilder.AddColumn<Guid>(
                name: "LiveSalesInvoiceId",
                table: "SalesInvoiceApprovals",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LiveTenantId",
                table: "SalesInvoiceApprovals",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SalesInvoiceIdentities",
                columns: table => new
                {
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesInvoiceIdentities", x => new { x.TenantId, x.InvoiceId });
                    table.ForeignKey(
                        name: "FK_SalesInvoiceIdentities_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SalesInvoiceHistorySnapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FormatVersion = table.Column<int>(type: "int", nullable: false),
                    Json = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesInvoiceHistorySnapshots", x => x.Id);
                    table.UniqueConstraint("AK_SalesInvoiceHistorySnapshots_TenantId_InvoiceId_Id", x => new { x.TenantId, x.InvoiceId, x.Id });
                    table.CheckConstraint("CK_SalesInvoiceHistorySnapshots_Format", "[FormatVersion]=1 AND ISJSON([Json])=1 AND JSON_VALUE([Json],'$.Version') IS NOT NULL AND JSON_VALUE([Json],'$.Version')='1' AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.TenantId')) IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.TenantId'))=[TenantId] AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.InvoiceId')) IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.InvoiceId'))=[InvoiceId]");
                    table.ForeignKey(
                        name: "FK_SalesInvoiceHistorySnapshots_SalesInvoiceIdentities_TenantId_InvoiceId",
                        columns: x => new { x.TenantId, x.InvoiceId },
                        principalTable: "SalesInvoiceIdentities",
                        principalColumns: new[] { "TenantId", "InvoiceId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SalesInvoiceBusinessEvents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    Revision = table.Column<int>(type: "int", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ActorUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ActorDisplayName = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ActorIsSystem = table.Column<bool>(type: "bit", nullable: false),
                    ActorNameIsIdentifier = table.Column<bool>(type: "bit", nullable: false),
                    InitiatorUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    InitiatorDisplayName = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    InitiatorIsSystem = table.Column<bool>(type: "bit", nullable: true),
                    OperationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BeforeSnapshotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AfterSnapshotId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesInvoiceBusinessEvents", x => x.Id);
                    table.CheckConstraint("CK_SalesInvoiceBusinessEvents_Actor", "([ActorIsSystem]=1 AND [ActorUserId] IS NULL) OR ([ActorIsSystem]=0 AND [ActorUserId] IS NOT NULL)");
                    table.CheckConstraint("CK_SalesInvoiceBusinessEvents_Kind", "[Kind] BETWEEN 0 AND 7 AND [Revision]>0");
                    table.ForeignKey(
                        name: "FK_SalesInvoiceBusinessEvents_SalesInvoiceHistorySnapshots_TenantId_InvoiceId_AfterSnapshotId",
                        columns: x => new { x.TenantId, x.InvoiceId, x.AfterSnapshotId },
                        principalTable: "SalesInvoiceHistorySnapshots",
                        principalColumns: new[] { "TenantId", "InvoiceId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesInvoiceBusinessEvents_SalesInvoiceHistorySnapshots_TenantId_InvoiceId_BeforeSnapshotId",
                        columns: x => new { x.TenantId, x.InvoiceId, x.BeforeSnapshotId },
                        principalTable: "SalesInvoiceHistorySnapshots",
                        principalColumns: new[] { "TenantId", "InvoiceId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesInvoiceBusinessEvents_SalesInvoiceIdentities_TenantId_InvoiceId",
                        columns: x => new { x.TenantId, x.InvoiceId },
                        principalTable: "SalesInvoiceIdentities",
                        principalColumns: new[] { "TenantId", "InvoiceId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceApprovals_LiveTenantId_LiveSalesInvoiceId",
                table: "SalesInvoiceApprovals",
                columns: new[] { "LiveTenantId", "LiveSalesInvoiceId" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoiceApprovals_LiveIdentity",
                table: "SalesInvoiceApprovals",
                sql: "([LiveTenantId] IS NULL AND [LiveSalesInvoiceId] IS NULL) OR ([LiveTenantId] IS NOT NULL AND [LiveSalesInvoiceId] IS NOT NULL AND [LiveTenantId]=[TenantId] AND [LiveSalesInvoiceId]=[SalesInvoiceId])");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceBusinessEvents_TenantId_InvoiceId_AfterSnapshotId",
                table: "SalesInvoiceBusinessEvents",
                columns: new[] { "TenantId", "InvoiceId", "AfterSnapshotId" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceBusinessEvents_TenantId_InvoiceId_BeforeSnapshotId",
                table: "SalesInvoiceBusinessEvents",
                columns: new[] { "TenantId", "InvoiceId", "BeforeSnapshotId" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceBusinessEvents_TenantId_InvoiceId_OccurredAt_Id",
                table: "SalesInvoiceBusinessEvents",
                columns: new[] { "TenantId", "InvoiceId", "OccurredAt", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceBusinessEvents_TenantId_InvoiceId_Revision_Kind",
                table: "SalesInvoiceBusinessEvents",
                columns: new[] { "TenantId", "InvoiceId", "Revision", "Kind" },
                unique: true);

            migrationBuilder.Sql("""
                INSERT INTO SalesInvoiceIdentities(TenantId,InvoiceId) SELECT TenantId,Id FROM SalesInvoices;
                UPDATE SalesInvoiceApprovals SET LiveTenantId=TenantId,LiveSalesInvoiceId=SalesInvoiceId;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceNumberReservations_SalesInvoiceIdentities_TenantId_InvoiceId",
                table: "InvoiceNumberReservations",
                columns: new[] { "TenantId", "InvoiceId" },
                principalTable: "SalesInvoiceIdentities",
                principalColumns: new[] { "TenantId", "InvoiceId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceApprovals_SalesInvoiceIdentities_TenantId_SalesInvoiceId",
                table: "SalesInvoiceApprovals",
                columns: new[] { "TenantId", "SalesInvoiceId" },
                principalTable: "SalesInvoiceIdentities",
                principalColumns: new[] { "TenantId", "InvoiceId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceApprovals_SalesInvoices_LiveTenantId_LiveSalesInvoiceId",
                table: "SalesInvoiceApprovals",
                columns: new[] { "LiveTenantId", "LiveSalesInvoiceId" },
                principalTable: "SalesInvoices",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_SalesInvoiceIdentities_TenantId_Id",
                table: "SalesInvoices",
                columns: new[] { "TenantId", "Id" },
                principalTable: "SalesInvoiceIdentities",
                principalColumns: new[] { "TenantId", "InvoiceId" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS(SELECT 1 FROM SalesInvoiceBusinessEvents) OR EXISTS(SELECT 1 FROM SalesInvoiceHistorySnapshots)
                THROW 51033,'History rollback would lose business evidence. Preserve new data and restore a verified backup instead.',1;
                """);
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceNumberReservations_SalesInvoiceIdentities_TenantId_InvoiceId",
                table: "InvoiceNumberReservations");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoiceApprovals_SalesInvoiceIdentities_TenantId_SalesInvoiceId",
                table: "SalesInvoiceApprovals");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoiceApprovals_SalesInvoices_LiveTenantId_LiveSalesInvoiceId",
                table: "SalesInvoiceApprovals");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_SalesInvoiceIdentities_TenantId_Id",
                table: "SalesInvoices");

            migrationBuilder.DropTable(
                name: "SalesInvoiceBusinessEvents");

            migrationBuilder.DropTable(
                name: "SalesInvoiceHistorySnapshots");

            migrationBuilder.DropTable(
                name: "SalesInvoiceIdentities");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoiceApprovals_LiveTenantId_LiveSalesInvoiceId",
                table: "SalesInvoiceApprovals");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoiceApprovals_LiveIdentity",
                table: "SalesInvoiceApprovals");

            migrationBuilder.DropColumn(
                name: "LiveSalesInvoiceId",
                table: "SalesInvoiceApprovals");

            migrationBuilder.DropColumn(
                name: "LiveTenantId",
                table: "SalesInvoiceApprovals");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceNumberReservations_SalesInvoices_TenantId_InvoiceId",
                table: "InvoiceNumberReservations",
                columns: new[] { "TenantId", "InvoiceId" },
                principalTable: "SalesInvoices",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoiceApprovals_SalesInvoices_TenantId_SalesInvoiceId",
                table: "SalesInvoiceApprovals",
                columns: new[] { "TenantId", "SalesInvoiceId" },
                principalTable: "SalesInvoices",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);
        }
    }
}
