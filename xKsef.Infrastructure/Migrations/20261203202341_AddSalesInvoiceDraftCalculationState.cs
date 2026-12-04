using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSalesInvoiceDraftCalculationState : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_SalesInvoiceLines_Inputs",
                table: "SalesInvoiceLines");

            migrationBuilder.AddColumn<string>(
                name: "CalculationIssues",
                table: "SalesInvoices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValueSql: "N'[]'");

            migrationBuilder.AddColumn<bool>(
                name: "ResultsBeforeGlobalDiscount",
                table: "SalesInvoices",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM SalesInvoiceLines WHERE Quantity < 0 OR UnitPrice < 0) THROW 51091, 'Cannot downgrade while Draft contains negative financial inputs.', 1;");
            migrationBuilder.DropColumn(
                name: "CalculationIssues",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "ResultsBeforeGlobalDiscount",
                table: "SalesInvoices");

            migrationBuilder.AddCheckConstraint(
                name: "CK_SalesInvoiceLines_Inputs",
                table: "SalesInvoiceLines",
                sql: "([Quantity] IS NULL OR [Quantity] >= 0) AND ([UnitPrice] IS NULL OR [UnitPrice] >= 0)");
        }
    }
}
