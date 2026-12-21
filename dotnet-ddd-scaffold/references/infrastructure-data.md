# Infrastructure: EF Core and the `Data/` folder

The base `<Solution>.Infrastructure`, and every `<Solution>.Infrastructure.<I>`, has the same `Data/` layout. It is there from the start, before any business entity.

```
Infrastructure[.<I>]/
├── AssemblyReference.cs
├── EfRepository.cs                     (integration: Ef<Id>Repository.cs)
├── ServiceCollectionExtensions.cs      (integration: <Id>ServiceCollectionExtensions.cs)
└── Data/
    ├── AppDbContext.cs                 (integration: <Id>DbContext.cs)
    ├── MigrationRestoreTemplate.txt    how to put views and seed scripts into a migration
    ├── Config/                         IEntityTypeConfiguration<T>, one per entity (+ BaseEntityTypeConfiguration)
    │   └── Views/                      ToView(...).HasNoKey() configurations
    ├── Constants/                      MigrationConstants partials: ViewsConstants, StoredProcedureConstants, SeedDataConstants
    ├── Helpers/MigrationBuilderExtensions.cs   SqlFromScript<T>(), DropView()
    ├── Interfaces/                     custom repository interfaces (IUserRepository, IAuditLogEntryRepository)
    ├── MasterSeedData/                 SeedMasterData.Seed(ModelBuilder) + SeedRole.cs + Scripts/*.sql
    ├── Models/<Area>/                  keyless view models (UserIncludeRole, AuditLogEntryFull)
    ├── Repositories/                   custom repositories over views/procs
    └── Views/<Area>/<View_Name>.sql    view definitions (embedded resources)
```

The csproj embeds the SQL: `<EmbeddedResource Include="Data\**\*.sql" />`.

## DbContext

- Constructor: `(IOptionsMonitor<DatabaseConfig>, IDomainEventDispatcher?, ILoggerFactory, IApplicationContext, ILogger<TContext>)`.
- `OnConfiguring` calls `UseSqlServer(DatabaseConfig.ConnectionString)` (an integration uses `<Id>ConnectionString`), plus lazy-loading proxies, and SQL logging when `LogSqlCommands` is on.
- `OnModelCreating` does `ApplyConfigurationsFromAssembly`, then `modelBuilder.Seed()`.
- `SaveChangesAsync` stamps created/modified fields, writes `AuditLogEntry` rows for `IAuditableEntity`, and validates role seeding.
- The `SavedChanges` event dispatches the domain events of tracked aggregates.
- `DbSet`s:
  - `AuditLogEntries`;
  - `#region Tables`: aggregate roots only (`-Mode aggregate` inserts `public DbSet<Customer> Customers => Set<Customer>();` here);
  - `#region Views`: keyless view models.

## Entity configuration

Configure every property explicitly, even when EF's conventions would already get it right.

```csharp
public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.GuidId).IsRequired().HasDefaultValueSql("newid()");
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(p => p.Name).IsUnique();
        builder.Property(p => p.IsActive).IsRequired();
    }
}
```

EF rules:
- Use navigation properties inside an aggregate, and ids across aggregates.
- Collections are read-only with backing fields; load them with `.Include()`.
- Enable cascade delete on one-to-many relationships.

## Views, stored procedures and seed scripts

1. Write the SQL in `Data/Views/<Area>/<View_Name>.sql` (or `Data/StoredProcedures/...`, `Data/MasterSeedData/Scripts/...`).
2. Add a constant class to `MigrationConstants` (`Data/Constants/ViewsConstants.cs`):
   ```csharp
   public class Customer : ViewsBase, IMigrationScript
   {
       public new static string Domain { get; set; } = "Customer";
       public static readonly string CustomerSummary = "Customer_Summary";
   }
   ```
3. Add a keyless model in `Data/Models/<Area>/`, a configuration in `Data/Config/Views/` (`builder.ToView(MigrationConstants.Views.Customer.CustomerSummary).HasNoKey();`), and a `DbSet` in `#region Views`.
4. Read it through a custom repository: an interface in `Data/Interfaces`, an implementation in `Data/Repositories` inheriting `EfRepository<TAggregate>`, registered in `AddDataRepositories`.
5. In the migration, call the script (see `MigrationRestoreTemplate.txt`):
   ```csharp
   migrationBuilder.SqlFromScript<Data.Constants.MigrationConstants.Views.Customer>(Data.Constants.MigrationConstants.Views.Customer.CustomerSummary);
   // Down:
   migrationBuilder.DropView(Data.Constants.MigrationConstants.Views.Customer.CustomerSummary);
   ```

`SqlFromScript<T>` loads the embedded resource `<Assembly>.Data.<Type>.<Domain>.<Name>.sql`. A missing resource throws "Embedded resource ... is missing".

## Seed data

`SeedMasterData.Seed(this ModelBuilder)` calls `SeedRole(SeedDate)` (Administrator, Developer, ApiClient) and any other `HasData` seeders. The first user is inserted by `MasterSeedData/Scripts/UserSeedData.sql`, which gets the `-AdminEmail` value at generation (placeholder `admin@example.com` when not given).

## Migrations

Run from the solution folder. The host project supplies configuration and the `Design` package.

```powershell
dotnet ef migrations add Initial --project Contoso.Orders.Infrastructure --startup-project Contoso.Orders.Api --context AppDbContext --output-dir Migrations
```

```powershell
dotnet ef database update --project Contoso.Orders.Infrastructure --startup-project Contoso.Orders.Api --context AppDbContext
```

For an integration, use `--project Contoso.Orders.Infrastructure.<I> --startup-project Contoso.Orders.Api.<I> --context <Id>DbContext`. After the initial migration, add a second migration (for example `SeedandViews`) and paste the `SqlFromScript` calls from `MigrationRestoreTemplate.txt` into its `Up`/`Down`. Add the template's `using <Solution>.Infrastructure[.<I>].Data.Helpers;` at the top of the migration file, or it won't compile.

## Repositories

- Generic: `EfRepository<T>(AppDbContext) : RepositoryBase<T>, IReadRepository<T>, IRepository<T> where T : class, IAggregateRoot` (Ardalis.Specification).
- Integration: `Ef<Id>Repository<T>(<Id>DbContext)`, registered for `IReadRepository<>`, `IRepository<>`, `I<Id>ReadRepository<>` and `I<Id>Repository<>`.
- Registration (`ServiceCollectionExtensions.AddInfrastructureServices`) runs `AddDbContext` → `AddDataRepositories` → `AddDomainEventDispatcher` → `AddExternalServices`. External typed `HttpClient`s go at the `// <scaffold:external-services>` marker.

## Connection strings

`SharedKernel/Data/DatabaseConfig` holds the connection strings. Adding an integration inserts one `public string? <Id>ConnectionString { get; set; }`, and nothing else in the file changes. Values live in `appsettings.<Env>.json` → `Database:*`, and real values in Key Vault or user secrets.
