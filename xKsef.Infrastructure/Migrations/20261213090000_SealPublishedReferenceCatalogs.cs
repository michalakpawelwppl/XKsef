using Microsoft.EntityFrameworkCore.Migrations;

namespace xKsef.Infrastructure.Migrations;

public sealed partial class SealPublishedReferenceCatalogs : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        foreach (var table in new[] { "ReferencePublications", "ReferenceVatRates", "ReferenceExemptionBases", "ReferenceCurrencies" })
        {
            var sequence = table == "ReferencePublications" ? "Sequence" : "Publication";
            migrationBuilder.Sql($"CREATE TRIGGER [TR_{table}_InsertEdition] ON [{table}] AFTER INSERT AS BEGIN SET NOCOUNT ON; IF ISNULL(APPLOCK_MODE('public','xKsef:reference-catalog:publication','Transaction'),'NoLock') <> 'Exclusive' THROW 51067, 'Reference inserts require the publication protocol.', 1; IF EXISTS (SELECT 1 FROM inserted i CROSS JOIN ReferenceCatalogHead h WHERE h.Id=1 AND i.[{sequence}] <= h.PublishedSequence) THROW 51067, 'Cannot append to a completed reference edition.', 1; END");
        }
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("IF EXISTS (SELECT 1 FROM ReferencePublications) THROW 51066, 'Cannot downgrade protection of published reference history.', 1;");
        foreach (var table in new[] { "ReferencePublications", "ReferenceVatRates", "ReferenceExemptionBases", "ReferenceCurrencies" })
            migrationBuilder.Sql($"DROP TRIGGER [TR_{table}_InsertEdition]");
    }
}
