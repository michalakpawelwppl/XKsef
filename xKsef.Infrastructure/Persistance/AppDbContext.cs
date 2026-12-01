using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using xKsef.Domain.Contractors;
using xKsef.Domain.Invoices;
using xKsef.Domain.Ksef.Authentication;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Authentication;
using xKsef.Infrastructure.Identity;
using xKsef.Infrastructure.Gus;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Infrastructure.Persistence;

public sealed partial class AppDbContext : IdentityDbContext<ApplicationUser>
{
    internal bool InvoiceTransactionDiscarded { get; set; }
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    {
    }

    public DbSet<BrowserSession> BrowserSessions => Set<BrowserSession>();
    public DbSet<GusCallPermitEntry> GusCallPermits => Set<GusCallPermitEntry>();

    public DbSet<StoredInvoice> Invoices => Set<StoredInvoice>();
    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<UserTenant> UserTenants => Set<UserTenant>();
    public DbSet<TaxEntity> TaxEntities => Set<TaxEntity>();
    public DbSet<KsefCredential> KsefCredentials => Set<KsefCredential>();

    public DbSet<KsefAuthenticationContext> KsefAuthenticationContexts => Set<KsefAuthenticationContext>();

    public DbSet<Contractor> Contractors => Set<Contractor>();
    public DbSet<ContractorsData> ContractorsData => Set<ContractorsData>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<AddressesData> AddressesData => Set<AddressesData>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
        => SaveChangesAsync(acceptAllChangesOnSuccess, CancellationToken.None).GetAwaiter().GetResult();

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        GuardBusinessHistory();
        GuardSalesInvoiceOperations();
        var roots = ChangeTracker.Entries<SalesInvoice>().Where(x => x.State != EntityState.Unchanged || x.Entity.PendingHistory.Count != 0)
            .Select(x => (x.Entity.TenantId, Id: x.Entity.Id))
            .Concat(ChangeTracker.Entries().Where(x => x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted
                && x.Entity is SalesInvoiceLine or SalesInvoiceParticipant or SalesInvoicePartySnapshot or SalesInvoiceTaxSummary or SalesInvoiceExchangeRateSnapshot or SalesInvoiceDetails or SalesInvoiceReference or SalesInvoiceApproval)
                .Select(x => ((Guid)x.Property("TenantId").CurrentValue!, (Guid)x.Property("SalesInvoiceId").CurrentValue!)))
            .Distinct().OrderBy(x => x.Item1).ThenBy(x => x.Item2).ToArray();
        await using var transaction = roots.Length != 0 && Database.IsSqlServer() && Database.CurrentTransaction is null
            ? await Database.BeginTransactionAsync(cancellationToken) : null;
        if (Database.IsSqlServer())
            foreach (var root in roots) await SalesInvoiceWriteLocks.AcquireAsync(this, root.Item1, root.Item2, cancellationToken);
        await PrepareSalesInvoiceHistoryAsync(cancellationToken);
        var count = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        if (transaction is not null) await transaction.CommitAsync(cancellationToken);
        AcknowledgeSalesInvoiceHistory(); return count;
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        if (Database.IsSqlServer())
        {
            modelBuilder.Entity<SalesInvoice>().ToTable(table => table.HasCheckConstraint("CK_SalesInvoices_ActionReasonsJson", "ISJSON([ActionReasons]) = 1"));
            modelBuilder.Entity<SalesInvoice>().ToTable(table => table.HasCheckConstraint("CK_SalesInvoices_Fa3Json", "ISJSON([Fa3]) = 1 AND JSON_VALUE([Fa3], '$.Version') IS NOT NULL AND JSON_VALUE([Fa3], '$.Version') = '1'"));
            modelBuilder.Entity<SalesInvoiceLine>().ToTable(table => table.HasCheckConstraint("CK_SalesInvoiceLines_Annex15Json", "ISJSON([Annex15]) = 1"));
            modelBuilder.Entity<xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeriesRevision>().ToTable(table => table.HasCheckConstraint("CK_InvoiceNumberSeriesHistory_Json", "ISJSON([Configuration]) = 1"));
            modelBuilder.Entity<SalesInvoiceApproval>().ToTable(table => table.HasCheckConstraint("CK_SalesInvoiceApprovals_Snapshot", "ISJSON([SnapshotJson]) = 1"));
            foreach (var entity in new[] { typeof(SalesInvoicePartySnapshot), typeof(SalesInvoiceDetails), typeof(SalesInvoiceParticipant) })
                modelBuilder.Entity(entity).ToTable(table => table.HasCheckConstraint("CK_" + entity.Name + "_Json", "ISJSON([Data]) = 1"));
        }
    }
}
