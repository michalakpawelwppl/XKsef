using System;
using xKsef.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AlignSalesInvoiceState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // First statement, inside the EF migration transaction: reject ambiguity before any DDL/DML.
            migrationBuilder.Sql(SalesInvoiceLegacyPreflightV1.GuardSql);
            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_FinalNumber",
                table: "SalesInvoices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_Status",
                table: "SalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoiceApprovals_TenantId_SalesInvoiceId",
                table: "SalesInvoiceApprovals");

            migrationBuilder.DropCheckConstraint(
                name: "CK_InvoiceNumberReservations_Resolution",
                table: "InvoiceNumberReservations");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "SalesInvoices",
                newName: "DocumentStatus");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoices_TenantId_Status_PlannedIssueDate_Id",
                table: "SalesInvoices",
                newName: "IX_SalesInvoices_TenantId_DocumentStatus_PlannedIssueDate_Id");

            migrationBuilder.AddColumn<bool>(
                name: "DefaultIsKsefRequired",
                table: "Tenants",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "ActionReasons",
                table: "SalesInvoices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<Guid>(
                name: "ActiveOperationId",
                table: "SalesInvoices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CurrentApprovalId",
                table: "SalesInvoices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "HasUncertainOutcome",
                table: "SalesInvoices",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "InvoiceIssueMode",
                table: "SalesInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsKsefRequired",
                table: "SalesInvoices",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "KsefStatus",
                table: "SalesInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastCompletedOperationId",
                table: "SalesInvoices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OriginalIssueMode",
                table: "SalesInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PendingInvoiceNumber",
                table: "SalesInvoices",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PendingNumberReservationId",
                table: "SalesInvoices",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResumeKsefStatus",
                table: "SalesInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SubmissionMode",
                table: "SalesInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LocalIssueMode",
                table: "InvoiceNumberReservations",
                type: "int",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE i SET DocumentStatus=CASE WHEN DocumentStatus=0 THEN 0 WHEN DocumentStatus=1 THEN 1 END,
                    IsKsefRequired=1, KsefStatus=CASE WHEN DocumentStatus=1 THEN 1 ELSE NULL END,
                    CurrentApprovalId=a.Id
                FROM SalesInvoices i LEFT JOIN SalesInvoiceApprovals a ON a.TenantId=i.TenantId AND a.SalesInvoiceId=i.Id;
                """);

            migrationBuilder.AddUniqueConstraint(
                name: "AK_SalesInvoiceApprovals_TenantId_SalesInvoiceId_Id",
                table: "SalesInvoiceApprovals",
                columns: new[] { "TenantId", "SalesInvoiceId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_TenantId_Id_CurrentApprovalId",
                table: "SalesInvoices",
                columns: new[] { "TenantId", "Id", "CurrentApprovalId" });

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_TenantId_Id_PendingNumberReservationId",
                table: "SalesInvoices",
                columns: new[] { "TenantId", "Id", "PendingNumberReservationId" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_AcceptedNumber",
                table: "SalesInvoices",
                sql: "([KsefStatus] = 3 AND [KsefNumber] IS NOT NULL AND LEN([KsefNumber]) > 0) OR (([KsefStatus] IS NULL OR [KsefStatus] <> 3) AND [KsefNumber] IS NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_ActionReasonsJson",
                table: "SalesInvoices",
                sql: "ISJSON([ActionReasons]) = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_ApprovalState",
                table: "SalesInvoices",
                sql: "([DocumentStatus] = 0 AND [CurrentApprovalId] IS NULL) OR ([DocumentStatus] <> 0 AND [CurrentApprovalId] IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_FinalNumber",
                table: "SalesInvoices",
                sql: "([FinalNumberReservationId] IS NULL AND [InvoiceNumber] IS NULL AND [NormalizedInvoiceNumber] IS NULL AND [KsefNumber] IS NULL) OR ([FinalNumberReservationId] IS NOT NULL AND [InvoiceNumber] IS NOT NULL AND [NormalizedInvoiceNumber] IS NOT NULL )");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_NumberState",
                table: "SalesInvoices",
                sql: "([DocumentStatus] IN (0,1) AND [InvoiceNumber] IS NULL AND [KsefNumber] IS NULL) OR ([DocumentStatus] IN (2,3) AND [InvoiceNumber] IS NOT NULL AND LEN([InvoiceNumber]) > 0)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_StateMatrix",
                table: "SalesInvoices",
                sql: "([DocumentStatus] = 0 AND [IsKsefRequired] = 0 AND [KsefStatus] IS NULL AND [InvoiceIssueMode] IS NULL) OR ([DocumentStatus] = 0 AND [IsKsefRequired] = 1 AND [KsefStatus] IS NULL AND [InvoiceIssueMode] IS NULL) OR ([DocumentStatus] = 1 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 0) AND [InvoiceIssueMode] IS NULL) OR ([DocumentStatus] = 1 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 1) AND [InvoiceIssueMode] IS NULL) OR ([DocumentStatus] = 1 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 2) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 0)) OR ([DocumentStatus] = 1 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 4) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 0)) OR ([DocumentStatus] = 1 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 5) AND [InvoiceIssueMode] IS NULL) OR ([DocumentStatus] = 1 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 5) AND [InvoiceIssueMode] IS NULL) OR ([DocumentStatus] = 1 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 5) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 0)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 0) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 4)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 0) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 0) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 1) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 1)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 1) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 2)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 1) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 3)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 1) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 1) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 2) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 1)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 2) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 2)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 2) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 3)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 2) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 2) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 3) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 0)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 3) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 0)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 3) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 1)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 3) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 2)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 3) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 3)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 4) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 1)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 4) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 2)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 4) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 3)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 4) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 4) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 5) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 1)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 5) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 2)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 5) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 3)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 5) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 2 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 5) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 3 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 0) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 3 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 0) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 3 AND [IsKsefRequired] = 0 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 4) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5)) OR ([DocumentStatus] = 3 AND [IsKsefRequired] = 1 AND ([KsefStatus] IS NOT NULL AND [KsefStatus] = 4) AND ([InvoiceIssueMode] IS NOT NULL AND [InvoiceIssueMode] = 5))");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_Status",
                table: "SalesInvoices",
                sql: "[DocumentStatus] BETWEEN 0 AND 3");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_UncertainOperation",
                table: "SalesInvoices",
                sql: "[HasUncertainOutcome] = 0 OR ([ActiveOperationId] IS NOT NULL AND [KsefStatus] IS NOT NULL AND [KsefStatus] IN (2,5) AND [SubmissionMode] IS NOT NULL AND [DocumentStatus] IN (1,2))");

            migrationBuilder.AddCheckConstraint(
                name: "CK_InvoiceNumberReservations_Resolution",
                table: "InvoiceNumberReservations",
                sql: "([State] IN (0,3) AND [LocalIssueMode] IS NULL AND [EvidenceId] IS NULL AND [KsefNumber] IS NULL AND [ResolvedAt] IS NULL AND [ResolvedBy] IS NULL AND [ConfirmedAt] IS NULL) OR ([State] IN (1,2) AND [EvidenceId] IS NOT NULL AND [ResolvedAt] IS NOT NULL AND [ResolvedBy] IS NOT NULL AND [ConfirmedAt] IS NOT NULL AND (([State] = 1 AND (([LocalIssueMode] IS NULL AND [KsefNumber] IS NOT NULL) OR ([LocalIssueMode] IS NOT NULL AND [LocalIssueMode] BETWEEN 1 AND 5 AND [KsefNumber] IS NULL))) OR ([State] = 2 AND [KsefNumber] IS NULL AND [LocalIssueMode] IS NULL)))");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_InvoiceNumberReservations_TenantId_Id_PendingNumberReservationId",
                table: "SalesInvoices",
                columns: new[] { "TenantId", "Id", "PendingNumberReservationId" },
                principalTable: "InvoiceNumberReservations",
                principalColumns: new[] { "TenantId", "InvoiceId", "Id" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_SalesInvoiceApprovals_TenantId_Id_CurrentApprovalId",
                table: "SalesInvoices",
                columns: new[] { "TenantId", "Id", "CurrentApprovalId" },
                principalTable: "SalesInvoiceApprovals",
                principalColumns: new[] { "TenantId", "SalesInvoiceId", "Id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM Tenants WHERE DefaultIsKsefRequired=0)
                  OR EXISTS (SELECT 1 FROM SalesInvoices i WHERE DocumentStatus NOT IN (0,1) OR IsKsefRequired=0 OR ActiveOperationId IS NOT NULL OR InvoiceIssueMode IS NOT NULL OR LastCompletedOperationId IS NOT NULL OR HasUncertainOutcome=1 OR ActionReasons<>N'[]' OR (DocumentStatus=0 AND EXISTS(SELECT 1 FROM SalesInvoiceApprovals a WHERE a.TenantId=i.TenantId AND a.SalesInvoiceId=i.Id)))
                  OR EXISTS (SELECT 1 FROM SalesInvoiceApprovals GROUP BY TenantId,SalesInvoiceId HAVING COUNT(*)>1)
                THROW 51032,'Unsafe rollback: preserve new data and restore a verified backup instead.',1;
                """);
            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_InvoiceNumberReservations_TenantId_Id_PendingNumberReservationId",
                table: "SalesInvoices");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_SalesInvoiceApprovals_TenantId_Id_CurrentApprovalId",
                table: "SalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoices_TenantId_Id_CurrentApprovalId",
                table: "SalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoices_TenantId_Id_PendingNumberReservationId",
                table: "SalesInvoices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_AcceptedNumber",
                table: "SalesInvoices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_ActionReasonsJson",
                table: "SalesInvoices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_ApprovalState",
                table: "SalesInvoices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_FinalNumber",
                table: "SalesInvoices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_NumberState",
                table: "SalesInvoices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_StateMatrix",
                table: "SalesInvoices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_Status",
                table: "SalesInvoices");

            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoices_UncertainOperation",
                table: "SalesInvoices");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_SalesInvoiceApprovals_TenantId_SalesInvoiceId_Id",
                table: "SalesInvoiceApprovals");

            migrationBuilder.DropCheckConstraint(
                name: "CK_InvoiceNumberReservations_Resolution",
                table: "InvoiceNumberReservations");

            migrationBuilder.DropColumn(
                name: "DefaultIsKsefRequired",
                table: "Tenants");

            migrationBuilder.DropColumn(
                name: "ActionReasons",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "ActiveOperationId",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "CurrentApprovalId",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "HasUncertainOutcome",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "InvoiceIssueMode",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "IsKsefRequired",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "KsefStatus",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "LastCompletedOperationId",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "OriginalIssueMode",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "PendingInvoiceNumber",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "PendingNumberReservationId",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "ResumeKsefStatus",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "SubmissionMode",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "LocalIssueMode",
                table: "InvoiceNumberReservations");

            migrationBuilder.Sql("UPDATE SalesInvoices SET DocumentStatus=CASE WHEN DocumentStatus=0 THEN 0 WHEN DocumentStatus=1 THEN 1 END");

            migrationBuilder.RenameColumn(
                name: "DocumentStatus",
                table: "SalesInvoices",
                newName: "Status");

            migrationBuilder.RenameIndex(
                name: "IX_SalesInvoices_TenantId_DocumentStatus_PlannedIssueDate_Id",
                table: "SalesInvoices",
                newName: "IX_SalesInvoices_TenantId_Status_PlannedIssueDate_Id");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_FinalNumber",
                table: "SalesInvoices",
                sql: "([FinalNumberReservationId] IS NULL AND [InvoiceNumber] IS NULL AND [NormalizedInvoiceNumber] IS NULL AND [KsefNumber] IS NULL) OR ([FinalNumberReservationId] IS NOT NULL AND [InvoiceNumber] IS NOT NULL AND [NormalizedInvoiceNumber] IS NOT NULL AND [KsefNumber] IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoices_Status",
                table: "SalesInvoices",
                sql: "[Status] BETWEEN 0 AND 5");

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoiceApprovals_TenantId_SalesInvoiceId",
                table: "SalesInvoiceApprovals",
                columns: new[] { "TenantId", "SalesInvoiceId" },
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_InvoiceNumberReservations_Resolution",
                table: "InvoiceNumberReservations",
                sql: "([State] IN (0,3) AND [EvidenceId] IS NULL AND [KsefNumber] IS NULL AND [ResolvedAt] IS NULL AND [ResolvedBy] IS NULL AND [ConfirmedAt] IS NULL) OR ([State] IN (1,2) AND [EvidenceId] IS NOT NULL AND [ResolvedAt] IS NOT NULL AND [ResolvedBy] IS NOT NULL AND [ConfirmedAt] IS NOT NULL AND (([State] = 1 AND [KsefNumber] IS NOT NULL) OR ([State] = 2 AND [KsefNumber] IS NULL)))");
        }
    }
}
