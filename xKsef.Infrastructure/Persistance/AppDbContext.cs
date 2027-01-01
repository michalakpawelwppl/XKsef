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
using xKsef.Domain.InvoiceNumberSeries;

namespace xKsef.Infrastructure.Persistence;

public sealed partial class AppDbContext : IdentityDbContext<ApplicationUser>
{
    internal SalesInvoiceOrdinals? OrdinalPreparation { get; set; }
    internal bool InvoiceTransactionDiscarded { get; set; }
    internal bool WritingProtectedAuthorization { get; private set; }
    public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.AddInterceptors(AuthorizationWriteInterceptor.Instance, SalesInvoiceReadInterceptor.Instance);

    public DbSet<BrowserSession> BrowserSessions => Set<BrowserSession>();
    public DbSet<GusCallPermitEntry> GusCallPermits => Set<GusCallPermitEntry>();

    public DbSet<StoredInvoice> Invoices => Set<StoredInvoice>();
    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<UserTenant> UserTenants => Set<UserTenant>();
    public DbSet<TaxEntity> TaxEntities => Set<TaxEntity>();
    public DbSet<TenantSellerProfile> TenantSellerProfiles => Set<TenantSellerProfile>();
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
        await SellerProfileTransactions.GuardWriteAsync(this, cancellationToken);
        await ProductWriteGuard.ValidateAsync(this, cancellationToken);
        GuardBusinessHistory();
        GuardSalesInvoiceOperations();
        ChangeTracker.DetectChanges();
        ProductSourceWriteGuard.Validate(this);
        if (ChangeTracker.Entries<ApplicationUser>().Any(x => x.State == EntityState.Deleted))
            throw new NotSupportedException("User deletion with possible cross-tenant cascades requires the maintenance protocol.");
        var authorizationTenants = ChangeTracker.Entries().Where(x => x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Where(x => x.Entity is TenantPermissionOverride
                || x.Entity is UserTenant && (x.State != EntityState.Modified || x.Property(nameof(UserTenant.Role)).IsModified)
                || x.Entity is Tenant && (x.State != EntityState.Modified || x.Property(nameof(Tenant.IsActive)).IsModified))
            .Select(x => x.Entity is Tenant tenant ? tenant.Id : (Guid)x.Property("TenantId").CurrentValue!).Distinct().ToArray();
        var roots = ChangeTracker.Entries<SalesInvoice>().Where(x => x.State != EntityState.Unchanged || x.Entity.PendingHistory.Count != 0)
            .Select(x => (x.Entity.TenantId, Id: x.Entity.Id))
            .Concat(ChangeTracker.Entries().Where(x => x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted
                && x.Entity is SalesInvoiceLine or SalesInvoiceParticipant or SalesInvoicePartySnapshot or SalesInvoiceTaxSummary or SalesInvoiceExchangeRateSnapshot or SalesInvoiceDetails or SalesInvoiceReference or SalesInvoiceApproval)
                .Select(x => ((Guid)x.Property("TenantId").CurrentValue!, (Guid)x.Property("SalesInvoiceId").CurrentValue!)))
            .Distinct().OrderBy(x => x.Item1.ToString("N"), StringComparer.Ordinal).ThenBy(x => x.Item2.ToString("N"), StringComparer.Ordinal).ToArray();
        var related = ChangeTracker.Entries().Where(x => (x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            && x.Metadata.FindProperty("TenantId") is not null && (x.Entity.GetType().Namespace?.StartsWith("xKsef.Domain.SalesInvoices", StringComparison.Ordinal) == true || x.Entity.GetType().Namespace == "xKsef.Domain.InvoiceNumberSeries")).ToArray();
        var businessTenants = roots.Select(x => x.Item1).Concat(related.Select(x => (Guid)x.Property("TenantId").CurrentValue!)).Distinct().ToArray();
        if (authorizationTenants.Length != 0 && businessTenants.Length != 0) throw new InvalidOperationException("Authorization changes and invoice writes cannot share a transaction.");
        if (businessTenants.Length > 1) throw new NotSupportedException("Multi-tenant invoice transactions are not supported.");
        var documents = roots.Select(x => x.Item2).Concat(related.Select(x =>
        {
            var property = x.Metadata.FindProperty("InvoiceId") ?? x.Metadata.FindProperty("SalesInvoiceId");
            return property is not null && x.Property(property.Name).CurrentValue is Guid id ? id : Guid.Empty;
        })).Where(x => x != Guid.Empty).ToArray();
        var seriesWrites = related.Where(x => x.Entity is xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeries or InvoiceNumberSeriesRevision or InvoiceNumberSeriesDefault)
            .Select(x => x.Entity is xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeries numberSeries ? numberSeries.Id : (Guid)x.Property("SeriesId").CurrentValue!).ToArray();
        var counterWrites = related.Where(x => x.Entity is InvoiceNumberCounter).Select(x => (InvoiceNumberCounter)x.Entity).Select(x => new ProtectedInvoiceCounter(x.SeriesId, x.Period)).ToArray();
        if (Database.CurrentTransaction is null && seriesWrites.Length != 0 && documents.Length != 0)
            throw new InvalidOperationException("Declare document and series resources in a protected transaction before combining their writes.");
        await using var transaction = Database.IsSqlServer() && Database.CurrentTransaction is null
            ? authorizationTenants.Length != 0 ? await TenantAuthorizationTransactions.BeginAuthorizationChangesAsync(this, authorizationTenants, cancellationToken)
                : businessTenants.Length != 0 ? seriesWrites.Length != 0 && documents.Length == 0
                    ? await TenantAuthorizationTransactions.BeginSeriesAdministrationAsync(this, businessTenants[0], seriesWrites, cancellationToken)
                    : await TenantAuthorizationTransactions.BeginDeclaredWritesAsync(this, businessTenants[0], documents, counterWrites.Select(x => x.SeriesId), counterWrites, cancellationToken) : null
            : null;
        if (Database.IsSqlServer())
            foreach (var tenant in authorizationTenants) await TenantAuthorizationTransactions.EnsureAsync(this, tenant, true, cancellationToken);
        if (Database.IsSqlServer())
        {
            foreach (var tenant in businessTenants) await TenantAuthorizationTransactions.EnsureAsync(this, tenant, false, cancellationToken);
            if (businessTenants.Length != 0)
            {
                foreach (var document in TenantAuthorizationTransactions.OrderIds(documents)) await SalesInvoiceWriteLocks.AcquireAsync(this, businessTenants[0], document, cancellationToken);
                foreach (var series in TenantAuthorizationTransactions.OrderIds(seriesWrites)) await TenantAuthorizationTransactions.SeriesAsync(this, businessTenants[0], series, cancellationToken, true);
                foreach (var counter in counterWrites.Distinct().OrderBy(x => x.SeriesId.ToString("N"), StringComparer.Ordinal).ThenBy(x => x.Period))
                    if (!await SqlTransactionLocks.AcquireAsync(this, $"xKsef:counter:{businessTenants[0]:N}:{counter.SeriesId:N}:{counter.Period}", 10000, cancellationToken))
                        throw new xKsef.Application.SalesInvoices.Operations.SalesInvoiceOperationConflictException("ConcurrencyConflict");
            }
        }
        if (Database.IsSqlServer()) await SalesInvoiceOrdinals.GuardAsync(this, cancellationToken);
        await PrepareSalesInvoiceHistoryAsync(cancellationToken);
        TenantAuthorizationTransactions.BeforeWrite(this);
        int count;
        WritingProtectedAuthorization = true;
        try { count = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken); }
        finally { WritingProtectedAuthorization = false; }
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
