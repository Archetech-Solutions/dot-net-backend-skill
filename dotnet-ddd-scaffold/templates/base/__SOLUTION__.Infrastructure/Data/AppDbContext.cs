using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using __SOLUTION__.Core.UserAggregate;
using __SOLUTION__.Infrastructure.Data.MasterSeedData;
using __SOLUTION__.Infrastructure.Data.Models.AuditLogEntry;
using __SOLUTION__.Infrastructure.Data.Models.Users;
using __SOLUTION__.SharedKernel.Audit;
using __SOLUTION__.SharedKernel.Data;
using __SOLUTION__.SharedKernel.Data.Auditing;
using __SOLUTION__.SharedKernel.Interfaces;
using System.Reflection;
using System.Text.Json;

namespace __SOLUTION__.Infrastructure.Data;

public class AppDbContext : DbContext
{
    private readonly IOptionsMonitor<DatabaseConfig>? _databaseConfig;
    private readonly IDomainEventDispatcher? _dispatcher;
    private readonly ILoggerFactory? _loggerFactory;
    private readonly IApplicationContext? _applicationContext;
    private readonly ILogger<AppDbContext> _logger;

    public AppDbContext(IOptionsMonitor<DatabaseConfig> databaseConfig,
        IDomainEventDispatcher? dispatcher, ILoggerFactory loggerFactory
        , IApplicationContext applicationContext, ILogger<AppDbContext> logger)

    {
        this._databaseConfig = databaseConfig;
        this._dispatcher = dispatcher;
        this._loggerFactory = loggerFactory;
        this._applicationContext = applicationContext;
        this._logger = logger;
        this.SavedChanges += ChangesSaved;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        Guard.Against.Null(_databaseConfig);

        optionsBuilder.UseSqlServer(_databaseConfig.CurrentValue.ConnectionString)
            .UseLazyLoadingProxies();

        if (_databaseConfig.CurrentValue.LogSqlCommands)
        {
            optionsBuilder.UseLoggerFactory(_loggerFactory)
                .EnableDetailedErrors();

            if (_databaseConfig.CurrentValue.ShowSensitiveData)
            {
                optionsBuilder.EnableSensitiveDataLogging();
            }
        }
    }

    // Only Aggregate Roots should be added here!!
    public DbSet<AuditLogEntry> AuditLogEntries => Set<AuditLogEntry>();


    //Tables

    #region Tables


    public DbSet<User> Users => Set<User>();
    #endregion


    //Views

    #region Views

    //View - Audit Log Entry
    public DbSet<AuditLogEntryFull> AuditLogEntryFull => Set<AuditLogEntryFull>();


    

    // Views - Users
    public DbSet<UserIncludeRole> UserIncludeRole => Set<UserIncludeRole>();
    
    #endregion

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        modelBuilder.Seed();
    }

    private void ChangesSaved(object? sender, SavedChangesEventArgs e)
    {
        if (_dispatcher == null) return;

        var entitiesWithEvents = ChangeTracker.Entries<IDomainEvents>()
            .Select(e => e.Entity)
            .Where(e => e.DomainEvents.Any())
            .ToArray();

        _dispatcher.DispatchAndClearEvents(entitiesWithEvents).GetAwaiter().GetResult();
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess) => SaveChangesAsync(acceptAllChangesOnSuccess)
        .GetAwaiter()
        .GetResult();

    public override int SaveChanges() => SaveChangesAsync(acceptAllChangesOnSuccess: true)
        .GetAwaiter()
        .GetResult();

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        var transactionDate = DateTime.Now;

        UpdateCreatedAndModifiedValues(transactionDate);
        var auditEntries = GetAuditEntries(transactionDate);

        await ValidateRoleCreation(cancellationToken);

        var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

        await SaveAuditEntries(auditEntries);
        return result;
    }

    private async Task ValidateRoleCreation(CancellationToken cancellationToken)
    {
        // Find all entities in the Added state
        var addedEntities = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Added)
            .ToList();

        foreach (var entry in addedEntities)
        {
            // Handle Role entities specifically
            if (entry.Entity is Role role)
            {
                // Check if entity with this ID already exists
                var exists = await Set<Role>().AnyAsync(r => r.Id == role.Id, cancellationToken);

                if (exists)
                {
                    // Set the state to Unchanged to prevent insert
                    entry.State = EntityState.Unchanged;
                    _logger.LogInformation("Role with ID {RoleId} already exists, skipping insert.", role.Id);
                }
            }

            // Add similar checks for other entity types as needed
        }

        await Task.CompletedTask;
    }

    private List<AuditEntry> GetAuditEntries(DateTime transactionDate)
    {
        Guard.Against.Null(_applicationContext);

        ChangeTracker.DetectChanges();
        List<AuditEntry> auditEntries = new();

        var entitiesToTrack = ChangeTracker.Entries()
                                           .Where(e => e.Entity is not AuditLogEntry &&
                                                         e.State != EntityState.Detached &&
                                                         e.State != EntityState.Unchanged &&
                                                         //e.State != EntityState.Added && //Comment out if logging inserts into AuditLog table is required
                                                         e.Entity is IAuditableEntity);

        foreach (var entry in entitiesToTrack)
        {

            var auditEntry = new AuditEntry()
            {
                EntityName = entry.Metadata.GetTableName() ?? entry.Metadata.ClrType.Name,
                ActionType = Enum.GetName(typeof(EntityState), entry.State) ?? "Unknown",
                Username = _applicationContext.CurrentUser,
                TimeStamp = transactionDate,
                CorrelationId = _applicationContext.CorrelationId,
                EntityId = entry.Properties.Single(p => p.Metadata.IsPrimaryKey()).CurrentValue?.ToString() ?? string.Empty,
                KeyValues = string.Empty,
                OldValues = entry.Properties.Any(p => p.IsTemporary) ? string.Empty :
                                                                        JsonSerializer.Serialize(entry.Properties
                                                                                                        .Where(_ => entry.State == EntityState.Deleted || entry.State == EntityState.Modified)
                                                                                                        .ToDictionary(p => p.Metadata.Name, p => p.OriginalValue)),
                NewValues = entry.Properties.Any(p => p.IsModified) ? string.Empty :
                    JsonSerializer.Serialize(entry.Properties
                        .Where(_ => entry.State == EntityState.Deleted || entry.State == EntityState.Modified)
                        .ToDictionary(p => p.Metadata.Name, p => p.OriginalValue)),
                Changes = entry.Properties
                                .Where(prop => prop.IsModified)
                                .Select(p => new ChangedProperty(p.Metadata.Name, $"{(p.OriginalValue is IValueObject vo && vo.GetType().GetProperty("Value") != null ? vo.GetType().GetProperty("Value")!.GetValue(vo) : p.OriginalValue)}", $"{(p.CurrentValue is IValueObject cv && cv.GetType().GetProperty("Value") != null ? cv.GetType().GetProperty("Value")!.GetValue(cv) : p.CurrentValue)}"))
                                .ToList(),

                AllProperties = entry.Properties.ToList(),

                // TempProperties are properties that are only generated on save, e.g. ID's
                // These properties will be set correctly after the audited entity has been saved
                TempProperties = entry.Properties.Where(p => p.IsTemporary).ToList(),
            };

            auditEntries.Add(auditEntry);

        }

        return auditEntries;
    }

    private Task SaveAuditEntries(List<AuditEntry> auditEntries)
    {
        if (auditEntries == null || auditEntries.Count == 0)
            return Task.CompletedTask;

        // For each temporary property in each audit entry - update the value in the audit entry to the actual (generated) value
        foreach (var entry in auditEntries)
        {
            foreach (PropertyEntry prop in entry.TempProperties)
            {
                if (prop.Metadata.IsPrimaryKey())
                {
                    entry.EntityId = $"{prop.CurrentValue}";
                }
                if (entry.Changes.Any(x => x.Property == prop.Metadata.Name))
                    entry.Changes.First(x => x.Property == prop.Metadata.Name).NewValue = $"{prop.CurrentValue}";
            }
            entry.KeyValues = JsonSerializer.Serialize(entry.AllProperties.Where(p => p.Metadata.IsPrimaryKey())
                .ToDictionary(p => p.Metadata.Name, p => p.CurrentValue));
        }

        AuditLogEntries.AddRange(auditEntries.Select(entry => entry.ToAuditLogEntry()));

        return SaveChangesAsync();
    }

    private void UpdateCreatedAndModifiedValues(DateTime transactionDate)
    {
        Guard.Against.Null(_applicationContext);

        var entries = ChangeTracker
                    .Entries<IAuditableEntity>()
                    .Where(t => t.Entity is not null &&
                                (
                                    t.State == EntityState.Deleted
                                    || t.State == EntityState.Added
                                    || t.State == EntityState.Modified
                                ));

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Property(a => a.CreatedOn).CurrentValue = transactionDate;
                entry.Property(a => a.CreatedBy).CurrentValue = _applicationContext.CurrentUser;
            }

            if (entry.State is EntityState.Modified or EntityState.Added)
            {
                entry.Property(a => a.ModifiedOn).CurrentValue = transactionDate;
                entry.Property(a => a.ModifiedBy).CurrentValue = _applicationContext.CurrentUser;
            }
        }
    }
}
