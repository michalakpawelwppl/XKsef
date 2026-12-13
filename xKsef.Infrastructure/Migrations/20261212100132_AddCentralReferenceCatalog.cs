using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace xKsef.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCentralReferenceCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReferencePublications",
                columns: table => new
                {
                    Sequence = table.Column<long>(type: "bigint", nullable: false),
                    Version = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Hash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ManifestJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferencePublications", x => x.Sequence);
                });

            migrationBuilder.CreateTable(
                name: "ReferenceCatalogHead",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    PublishedSequence = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceCatalogHead", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReferenceCatalogHead_ReferencePublications_PublishedSequence",
                        column: x => x.PublishedSequence,
                        principalTable: "ReferencePublications",
                        principalColumn: "Sequence");
                });

            migrationBuilder.CreateTable(
                name: "ReferenceCurrencies",
                columns: table => new
                {
                    Publication = table.Column<long>(type: "bigint", nullable: false),
                    Id = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    DefinitionJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceCurrencies", x => new { x.Publication, x.Id });
                    table.ForeignKey(
                        name: "FK_ReferenceCurrencies_ReferencePublications_Publication",
                        column: x => x.Publication,
                        principalTable: "ReferencePublications",
                        principalColumn: "Sequence");
                });

            migrationBuilder.CreateTable(
                name: "ReferenceExemptionBases",
                columns: table => new
                {
                    Publication = table.Column<long>(type: "bigint", nullable: false),
                    Id = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    DefinitionJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceExemptionBases", x => new { x.Publication, x.Id });
                    table.ForeignKey(
                        name: "FK_ReferenceExemptionBases_ReferencePublications_Publication",
                        column: x => x.Publication,
                        principalTable: "ReferencePublications",
                        principalColumn: "Sequence");
                });

            migrationBuilder.CreateTable(
                name: "ReferenceVatRates",
                columns: table => new
                {
                    Publication = table.Column<long>(type: "bigint", nullable: false),
                    Id = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    DefinitionJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReferenceVatRates", x => new { x.Publication, x.Id });
                    table.ForeignKey(
                        name: "FK_ReferenceVatRates_ReferencePublications_Publication",
                        column: x => x.Publication,
                        principalTable: "ReferencePublications",
                        principalColumn: "Sequence");
                });

            migrationBuilder.InsertData(
                table: "ReferenceCatalogHead",
                columns: new[] { "Id", "PublishedSequence" },
                values: new object[] { 1, null });

            migrationBuilder.CreateIndex(
                name: "IX_ReferenceCatalogHead_PublishedSequence",
                table: "ReferenceCatalogHead",
                column: "PublishedSequence");

            migrationBuilder.CreateIndex(
                name: "IX_ReferencePublications_Version",
                table: "ReferencePublications",
                column: "Version",
                unique: true);

            // Published editions are append-only. A later edition never rewrites an earlier one.
            foreach (var table in new[] { "ReferencePublications", "ReferenceVatRates", "ReferenceExemptionBases", "ReferenceCurrencies" })
                migrationBuilder.Sql($"CREATE TRIGGER [TR_{table}_Immutable] ON [{table}] AFTER UPDATE, DELETE AS BEGIN SET NOCOUNT ON; THROW 51065, 'Published reference data is immutable.', 1; END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM ReferencePublications) THROW 51066, 'Cannot remove published reference history.', 1;");
            migrationBuilder.DropTable(
                name: "ReferenceCatalogHead");

            migrationBuilder.DropTable(
                name: "ReferenceCurrencies");

            migrationBuilder.DropTable(
                name: "ReferenceExemptionBases");

            migrationBuilder.DropTable(
                name: "ReferenceVatRates");

            migrationBuilder.DropTable(
                name: "ReferencePublications");
        }
    }
}
