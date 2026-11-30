using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesInvoiceOperations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SalesInvoiceOperations",
                columns: table => new
                {
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OperationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    InitiatorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    InitiatorName = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    HashVersion = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    InputHash = table.Column<byte[]>(type: "binary(32)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ResultCode = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    ResultInvoiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ReservationId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResultRevision = table.Column<int>(type: "int", nullable: true),
                    ResultVersion = table.Column<byte[]>(type: "binary(8)", nullable: true),
                    ResultDocumentStatus = table.Column<int>(type: "int", nullable: true),
                    ResultKsefStatus = table.Column<int>(type: "int", nullable: true),
                    ResultIssueMode = table.Column<int>(type: "int", nullable: true),
                    ResultInvoiceNumber = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ResultKsefNumber = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesInvoiceOperations", x => new { x.TenantId, x.OperationId });
                    table.CheckConstraint("CK_SalesInvoiceOperations_CompletedResult", "[Status]<>1 OR [ResultInvoiceId] IS NOT NULL");
                    table.CheckConstraint("CK_SalesInvoiceOperations_Kind", "[Kind] BETWEEN 0 AND 3");
                    table.CheckConstraint("CK_SalesInvoiceOperations_ResultKsefStatus", "[ResultKsefStatus] IS NULL OR [ResultKsefStatus] BETWEEN 0 AND 5");
                    table.CheckConstraint("CK_SalesInvoiceOperations_ResultIssueMode", "[ResultIssueMode] IS NULL OR [ResultIssueMode] BETWEEN 0 AND 5");
                    table.CheckConstraint("CK_SalesInvoiceOperations_Result", "([ResultInvoiceId] IS NULL AND [ResultRevision] IS NULL AND [ResultVersion] IS NULL AND [ResultDocumentStatus] IS NULL AND [ResultKsefStatus] IS NULL AND [ResultIssueMode] IS NULL AND [ResultInvoiceNumber] IS NULL AND [ResultKsefNumber] IS NULL) OR ([ResultInvoiceId] IS NOT NULL AND [ResultInvoiceId]=[InvoiceId] AND [ResultRevision] IS NOT NULL AND [ResultRevision]>0 AND [ResultVersion] IS NOT NULL AND [ResultDocumentStatus] IS NOT NULL AND [ResultDocumentStatus] BETWEEN 0 AND 3)");
                    table.CheckConstraint("CK_SalesInvoiceOperations_Status", "([Status]=0 AND [CompletedAt] IS NULL) OR ([Status] IN (1,2) AND [CompletedAt] IS NOT NULL AND [CompletedAt]>=[CreatedAt])");
                    table.ForeignKey(
                        name: "FK_SalesInvoiceOperations_InvoiceNumberReservations_TenantId_InvoiceId_ReservationId",
                        columns: x => new { x.TenantId, x.InvoiceId, x.ReservationId },
                        principalTable: "InvoiceNumberReservations",
                        principalColumns: new[] { "TenantId", "InvoiceId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesInvoiceOperations_SalesInvoiceIdentities_TenantId_ResultInvoiceId",
                        columns: x => new { x.TenantId, x.ResultInvoiceId },
                        principalTable: "SalesInvoiceIdentities",
                        principalColumns: new[] { "TenantId", "InvoiceId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SalesInvoiceOperations_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceOperations_TenantId_InvoiceId_CreatedAt",
                table: "SalesInvoiceOperations",
                columns: new[] { "TenantId", "InvoiceId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceOperations_TenantId_InvoiceId_ReservationId",
                table: "SalesInvoiceOperations",
                columns: new[] { "TenantId", "InvoiceId", "ReservationId" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceOperations_TenantId_ResultInvoiceId",
                table: "SalesInvoiceOperations",
                columns: new[] { "TenantId", "ResultInvoiceId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM SalesInvoiceOperations WITH (TABLOCKX,HOLDLOCK)) THROW 51034,'Unsafe rollback: preserve the operation registry and restore a verified backup instead.',1;");
            migrationBuilder.DropTable(
                name: "SalesInvoiceOperations");
        }
    }
}
